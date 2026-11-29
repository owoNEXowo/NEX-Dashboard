const assert = require("node:assert/strict");
const fs = require("node:fs");
const path = require("node:path");
const http = require("node:http");
const crypto = require("node:crypto");
const { chromium, firefox } = require("playwright");
const root = path.resolve(__dirname, "..");
const mime = {".html":"text/html; charset=utf-8",".png":"image/png",".webp":"image/webp",".svg":"image/svg+xml"};
const server = http.createServer((req,res)=>{
  const name=decodeURIComponent(new URL(req.url,"http://127.0.0.1").pathname);
  const target=path.resolve(root,"."+ (name==="/" ? "/index.html":name));
  if(!target.startsWith(root+path.sep)){res.writeHead(403).end();return;}
  fs.readFile(target,(err,data)=>{
    if(err){res.writeHead(404).end();return;}
    res.writeHead(200,{"Content-Type":mime[path.extname(target)]||"application/octet-stream"});
    res.end(data);
  });
});
async function check(browserType,base){
  const browser=await browserType.launch({headless:true});
  try{
    const page=await browser.newPage({viewport:{width:1440,height:900},reducedMotion:"reduce"});
    const errors=[];
    page.on("pageerror",error=>errors.push(String(error)));
    await page.route("https://api.github.com/**",route=>route.fulfill({status:200,contentType:"application/json",body:"[]"}));
    await page.addInitScript(()=>{Object.defineProperty(navigator,"clipboard",{configurable:true,value:{writeText:async text=>{window.__copiedCommand=text;}}});});
    await page.goto(base+"?lang=en");
    await page.waitForFunction(()=>document.querySelector(".brand-logo").naturalWidth>0);
    assert.equal(await page.locator(".feature-card").count(),9);
    const card=page.locator("#feature-1");
    await card.locator("summary").click();
    assert.equal(await card.evaluate(el=>el.open),true);
    assert.ok(await card.locator(".feature-detail").isVisible());
    await card.locator(".feature-preview").click();
    await page.waitForFunction(()=>document.querySelector("#image-viewer").open);
    await page.waitForFunction(()=>document.querySelector("#viewer-image").naturalWidth>0);
    assert.equal(await page.locator("#viewer-image").getAttribute("src"),"system-monitor.png");
    await page.keyboard.press("ArrowRight");
    assert.notEqual(await page.locator("#viewer-image").getAttribute("src"),"system-monitor.png");
    await page.keyboard.press("ArrowLeft");
    assert.equal(await page.locator("#viewer-image").getAttribute("src"),"system-monitor.png");
    await page.keyboard.press("Escape");
    await page.waitForFunction(()=>!document.querySelector("#image-viewer").open);
    await page.waitForFunction(()=>!document.body.classList.contains("viewer-open"));
    await card.locator("summary").click();
    assert.equal(await card.evaluate(el=>el.open),false);
    const gallery=page.locator(".gallery>a").first();
    await gallery.click();
    assert.equal(await page.locator("#image-viewer").evaluate(el=>el.open),true);
    await page.locator("#viewer-next").click();
    await page.locator("#viewer-prev").click();
    await page.locator("#viewer-close").click();
    await page.waitForFunction(()=>!document.querySelector("#image-viewer").open);
    for(const lang of ["ru","de","en"]){
      await page.locator("#lang").selectOption(lang);
      assert.equal(await page.locator("html").getAttribute("lang"),lang);
      assert.ok((await page.locator("#feature-1 .feature-title").textContent()).trim());
      assert.ok((await page.locator("#feature-9 .feature-detail p").textContent()).trim());
    }
    const command=await page.locator("#install-command").textContent();
    for(const file of ["README.md","README.ru.md","README.de.md"]){
      const readme=fs.readFileSync(path.join(root,file),"utf8");
      const match=readme.match(/\x60\x60\x60powershell\r?\n([^\r\n]+)\r?\n\x60\x60\x60/);
      assert.ok(match,file+" installation block missing");
      assert.equal(match[1],command,file+" command differs from website");
    }
    const sha=crypto.createHash("sha256").update(fs.readFileSync(path.join(root,"install.ps1"))).digest("hex");
    assert.ok(command.includes(sha),"Installer hash must match source");
    await page.locator(".command-details summary").click();
    await page.locator("#copy-command").click();
    await page.waitForFunction(()=>typeof window.__copiedCommand==="string");
    assert.equal(await page.evaluate(()=>window.__copiedCommand),command);
    await page.locator(".command-details summary").click();
    assert.equal(await page.locator(".hero-brand").evaluate(el=>getComputedStyle(el).animationName),"none");
    await page.setViewportSize({width:390,height:844});
    for(const lang of ["en","ru","de"]){
      await page.locator("#lang").selectOption(lang);
      assert.ok(await page.evaluate(()=>document.documentElement.scrollWidth<=window.innerWidth+1),"Mobile horizontal overflow: "+lang);
    }
    assert.deepEqual(errors,[],"Page JavaScript errors");
    console.log(browserType.name()+": website smoke checks passed");
  }finally{await browser.close();}
}
(async()=>{
  await new Promise(resolve=>server.listen(0,"127.0.0.1",resolve));
  try{
    const base="http://127.0.0.1:"+server.address().port+"/";
    await check(chromium,base);
    await check(firefox,base);
  }finally{server.close();}
})().catch(err=>{console.error(err);process.exitCode=1;});
