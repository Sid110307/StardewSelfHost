// node mkdeps.js "<game>/Stardew Valley.deps.json" present.txt out.json   (present.txt: DLL names in the server's game folder)
const fs=require('fs');
const [,, src, presentFile, out]=process.argv;
const present=new Set(fs.readFileSync(presentFile,'utf8').split(/\r?\n/).filter(Boolean));
const j=JSON.parse(fs.readFileSync(src,'utf8'));
const oldKey=j.runtimeTarget.name; const newKey='.NETCoreApp,Version=v6.0/linux-arm64';
const tgt=j.targets[oldKey]; delete j.targets[oldKey];
for(const k of Object.keys(tgt)){
  if(k.startsWith('runtimepack.')){delete tgt[k];continue;}
  const e=tgt[k];
  if(e.dependencies) for(const d of Object.keys(e.dependencies)) if(d.startsWith('runtimepack.')) delete e.dependencies[d];
  delete e.native;
  if(e.runtime) for(const f of Object.keys(e.runtime)){ const b=f.split('/').pop(); if(!present.has(b)) delete e.runtime[f]; }
}
j.targets[newKey]=tgt; j.runtimeTarget.name=newKey;
for(const k of Object.keys(j.libraries)) if(k.startsWith('runtimepack.')) delete j.libraries[k];
fs.writeFileSync(out,JSON.stringify(j,null,2));
