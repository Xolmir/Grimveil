const $=q=>document.querySelector(q), form=$('form'), modal=$('dialog');
let session, register=false, next='leaders', revision=0;
async function api(path,method='GET',body){
  const headers={'Content-Type':'application/json'};
  const ranking=path==='leaders' && method==='GET';
  if(session && !ranking) headers.Authorization='Bearer '+session.token;
  const r=await fetch('/api/'+path,{headers,method,credentials:'omit',body:JSON.stringify(body)});
  if(r.status===204)return;
  const data=await r.json().catch(()=>null);
  if(!r.ok)throw Error(data?.message || (r.status===401?'Giriş bilgilerini veya oturum süreni kontrol et.':'İşlem tamamlanamadı.'));
  return data;
}
function showAuth(view){
  next=view;
  $('#error').textContent='';
  modal.showModal();
}
$('#switch').onclick=()=>{
  register=!register;
  $('#action').textContent=$('#submit').textContent=register?'Hesap oluştur':'Giriş yap';
  $('#switch').textContent=register?'Giriş yap':'Hesap oluştur';
  form.pass.autocomplete=register?'new-password':'current-password';
  $('#error').textContent='';
};
$('#close').onclick=()=>modal.close();
form.onsubmit=async e=>{
  e.preventDefault();
  $('#submit').disabled=true;
  try{
    const body={name:form.user.value,password:form.pass.value};
    if(register){await api('auth/register','POST',body);$('#switch').click()}
    session=await api('auth/login','POST',body);
    form.reset();modal.close();show(next);
  }catch(err){$('#error').textContent=err.message}
  finally{$('#submit').disabled=false}
};
$('#account').onclick=async()=>{
  if(!session)return showAuth('runs');
  try{await api('auth/logout','POST')}catch{alert('Sunucu oturumu doğrulanamadı. Yerel oturum kapatıldı.')}
  session=null;show('leaders');
};
document.querySelectorAll('[data-view]').forEach(b=>b.onclick=()=>show(b.dataset.view));
function add(parent,tag,value){
  const el=document.createElement(tag);
  el.textContent=value;parent.append(el);return el;
}
async function show(view){
  const rank=view==='leaders',admin=view==='admin/runs';
  if(!rank&&!session)return showAuth(view);
  const rev=++revision;
  $('#admin').hidden=session?.role!=='Admin';
  $('#account').textContent=session?'Çıkış yap':'Giriş yap';
  $('#who').textContent=session?.name||'Ziyaretçi';
  document.querySelectorAll('[data-view]').forEach(b=>b.classList.toggle('active',b.dataset.view===view));
  $('#title').textContent=rank?'En iyi seferler':admin?'Tüm oyuncular':'Sefer geçmişi';
  $('#info').textContent=rank?'Önce zafer, sonra en yüksek kat ve en kısa süre. Provalar sayılmaz.':
    admin?'En son 50 kayıt. Silme işlemi geri alınamaz.':'Özet ana oyunu kapsar. Son 50 kaydına provalar da dahildir.';
  const list=$('#list'),stats=$('#stats');
  list.replaceChildren();stats.replaceChildren();
  try{
    const rows=await api(view);
    if(rev!==revision)return;
    if(view==='runs'){
      const s=await api('stats');
      if(rev!==revision)return;
      ['Sefer','Zafer','En iyi kat','Düşman'].forEach((t,i)=>add(add(stats,'div',t),'b',[s.games,s.wins,s.highest,s.kills][i]));
    }
    if(!rows.length)return add(list,'p','Henüz kayıt yok. Oyunda bu hesapla tamamladığın seferler otomatik eklenir.');
    const head=add(list,'div','');head.className='row';
    ['#',rank||admin?'Oyuncu':'Tarih','Kat','Düşman',admin?'İşlem':'Süre'].forEach(t=>add(head,'span',t));
    rows.forEach((r,i)=>{
      const row=add(list,'div','');row.className='row';
      add(row,'span',i+1);
      const name=add(row,'b',rank||admin?r.player:new Date(/(Z|[+-]\d\d:\d\d)$/.test(r.playedAt)?r.playedAt:r.playedAt+'Z').toLocaleString('tr-TR',{dateStyle:'short',timeStyle:'short'}));
      add(name,'i',(r.hero==='Knight'?'Şövalye':'Avcı')+(r.practice?' · Prova':''));
      add(row,'span',r.won?'Zafer':r.floor).className=r.won?'win':'';
      add(row,'span',r.kills);
      if(admin){
        const del=add(row,'button','Sil');del.className='del';
        del.onclick=async()=>{
          if(confirm(r.player+' için bu sefer silinsin mi?')){
            try{await api('admin/runs/'+r.id,'DELETE');show(view)}catch(e){alert(e.message)}
          }
        };
      }else add(row,'span',Math.floor(r.seconds/60)+':'+String(r.seconds%60).padStart(2,'0'));
    });
  }catch(err){$('#info').textContent=err.message}
}
show('leaders');
