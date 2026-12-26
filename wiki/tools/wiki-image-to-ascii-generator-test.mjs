// Deterministic DOM/canvas test double; does not replace browser QA.  Run with Node.js.
import fs from 'node:fs';
import vm from 'node:vm';
import assert from 'node:assert/strict';
const src=fs.readFileSync(new URL('./wiki-image-to-ascii-generator.html', import.meta.url),'utf8').match(/<script>([\s\S]*?)<\/script>/)[1];
const initial={width:80,height:43,preset:'80x43',fit:'fit',horizontal:'0.5',vertical:'0.5',style:'shaded',contrast:1,brightness:0,ramp:'',ratio:.5,zoom:12};
const elements={};function element(id){return elements[id]??={value:String(initial[id]??''),checked:false,disabled:false,style:{},classList:{toggle(){}},addEventListener(){},textContent:''};}
const doc={getElementById:element,addEventListener(){},createElement(name){if(name!=='canvas')return element(name);
 const c={width:1,height:1};c.getContext=()=>{let box;return {measureText:()=>({width:7.2}),drawImage(im,x,y,w,h){box={im,x,y,w,h}},getImageData(){const data=new Uint8ClampedArray(c.width*c.height*4);for(let y=0;y<c.height;y++)for(let x=0;x<c.width;x++){if(x+.5<box.x||x+.5>=box.x+box.w||y+.5<box.y||y+.5>=box.y+box.h)continue;const u=(x+.5-box.x)/box.w,v=(y+.5-box.y)/box.h,k=(y*c.width+x)*4;if(u<.1||u>.9||v<.1||v>.9)continue;data[k]=data[k+1]=data[k+2]=u<.5?0:130;data[k+3]=255;}return {data}}}};return c;}};
const env=vm.createContext({document:doc,requestAnimationFrame(){},cancelAnimationFrame(){},console});vm.runInContext(src,env);
function run(code){return vm.runInContext(code,env)}
function change(k,v){element(k).value=String(v)}
function grid(w,h){change('width',w);change('height',h);run('generate()');const rows=element('result').value.split('\n');assert.equal(rows.length,h);assert.ok(rows.every(l=>l.length===w));assert.ok(rows.every(l=>/^[ -~]*$/.test(l)));return rows}
run('image={naturalWidth:320,naturalHeight:160}');
for(const [w,h] of [[1,1],[40,20],[80,24],[80,43],[120,60],[200,100],[37,19],[400,240]])grid(w,h);
const normal=grid(80,43);assert.ok(normal.some(l=>l.includes('@')));assert.equal(normal[0],' '.repeat(80));
for(const mode of ['fit','fill','stretch']){change('fit',mode);grid(80,43)}
change('fit','fit');change('vertical',0);const top=grid(80,43);change('vertical',1);const bottom=grid(80,43);assert.notDeepEqual(top,bottom);
for(const mode of ['outline','silhouette','traditional','shaded']){change('style',mode);assert.ok(grid(80,43).some(l=>l.trim()),mode)}
change('ramp',' .@');assert.ok(grid(80,43).every(l=>/^[ .@]*$/.test(l)));change('ramp','é');run('generate()');assert.equal(element('result').value,'');change('ramp','');
element('invert').checked=true;assert.equal(grid(80,43)[0],' '.repeat(80));element('invert').checked=false;
element('lock').checked=true;change('width',80);run("syncLock('width')");assert.equal(+element('height').value,20);change('height',24);run("syncLock('height')");assert.equal(+element('width').value,96);
change('width',0);run('generate()');assert.equal(element('result').value,'');
const rect=run("placement(320,160,80,43,.5,'fit',.5,.5)");assert.equal(rect.w,80);assert.equal(rect.h,20);assert.equal(rect.y,11.5);
const fill=run("placement(320,160,80,43,.5,'fill',.5,.5)");assert.equal(fill.w,172);assert.equal(fill.h,43);assert.equal(fill.x,-46);
console.log('PASS: actual embedded script executed in a DOM/canvas test double; dimensions, presets, limits, fit/fill geometry, alignment, styles, transparency, inversion, custom character validation, proportion lock.');
