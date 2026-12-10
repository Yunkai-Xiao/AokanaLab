import fs from 'node:fs/promises';
import path from 'node:path';
import {fileURLToPath} from 'node:url';
import {build} from 'esbuild';
const base=path.dirname(fileURLToPath(import.meta.url)),deps=path.join(base,'node_modules'),out=path.resolve(base,'../reports/RFQ-Intake');
const read=(p)=>fs.readFile(p,'utf8');
const resource=async(p)=>(await fs.readFile(p)).toString('base64');
await fs.mkdir(out,{recursive:true});
const resources={pdf:await resource(path.join(deps,'pdfjs-dist/build/pdf.min.mjs')),worker:await resource(path.join(deps,'pdfjs-dist/build/pdf.worker.min.mjs')),sample:await resource(path.resolve(base,'../reports/Flexyshop-Estimator-Workbench/Sample mail/01 - Original RFQ.eml'))};
const result=await build({entryPoints:[path.join(base,'desk.js')],bundle:true,format:'esm',target:'es2022',write:false,legalComments:'inline'});
const css=await read(path.join(base,"style.css"));
const html=(await read(path.join(base,'index.html'))).replace('__CSS__',()=>css).replace('__RESOURCES__',()=>JSON.stringify(resources)).replace('__APP__',()=>result.outputFiles[0].text.replace(/<\/script/gi,'<\\/script'));
await fs.writeFile(path.join(out,'Start-Demo.html'),html);
const licenses=[['PDF.js','pdfjs-dist/LICENSE'],['PostalMime','postal-mime/LICENSE.txt'],['JSZip','jszip/LICENSE.markdown'],['ExcelJS','exceljs/LICENSE']];
await fs.writeFile(path.join(out,'Third-party notices.txt'),(await Promise.all(licenses.map(async([n,p])=>n+'\n'+await read(path.join(deps,p))))).join('\n\n'));

