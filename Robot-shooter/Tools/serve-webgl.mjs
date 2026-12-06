import http from 'node:http';
import fs from 'node:fs/promises';
import path from 'node:path';
const root=path.resolve(process.argv[2]||'Builds/WebGL');
const port=Number(process.argv[3]||8088);
try { await fs.access(path.join(root,'index.html')); }
catch { throw new Error('No playable WebGL build exists at '+root+'. Build successfully before starting the preview server.'); }
const types={'.html':'text/html','.js':'application/javascript','.wasm':'application/wasm','.png':'image/png','.json':'application/json','.css':'text/css'};
http.createServer(async(req,res)=>{
  try{
    const url=new URL(req.url,'http://127.0.0.1');
    let file=path.resolve(root,'.'+decodeURIComponent(url.pathname));
    if(file!==root&&!file.startsWith(root+path.sep)){res.writeHead(403);res.end();return;}
    if((await fs.stat(file)).isDirectory())file=path.join(file,'index.html');
    const body=await fs.readFile(file);
    res.writeHead(200,{'Content-Type':types[path.extname(file)]||'application/octet-stream','Content-Length':body.byteLength,'Cache-Control':'no-store'});
    res.end(body);
  }catch{res.writeHead(404);res.end('Not found');}
}).listen(port,'127.0.0.1',()=>console.log('Local WebGL review: http://127.0.0.1:'+port));
