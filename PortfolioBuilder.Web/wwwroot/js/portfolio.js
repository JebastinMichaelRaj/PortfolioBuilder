/* ===================================================
   Portfolio Builder — Public Portfolio JavaScript
   =================================================== */
(function(){
  'use strict';

  // ── Navbar scroll ──
  const nav = document.getElementById('pfNav');
  if(nav){
    window.addEventListener('scroll', () => nav.classList.toggle('scrolled', scrollY > 60), {passive:true});
  }

  // ── Typed role text ──
  const el = document.getElementById('typedRole');
  if(el){
    const roles = (el.dataset.roles||'Developer').split('|').filter(Boolean);
    let ri=0,ci=0,del=false;
    function tick(){
      const cur=roles[ri];
      el.textContent=del?cur.slice(0,ci--):cur.slice(0,ci++);
      let t=del?55:105;
      if(!del&&ci>cur.length){t=2200;del=true;}
      else if(del&&ci<0){del=false;ri=(ri+1)%roles.length;ci=0;t=400;}
      setTimeout(tick,t);
    }
    tick();
  }

  // ── Fade-up on scroll ──
  const io = new IntersectionObserver(entries=>{
    entries.forEach((e,i)=>{
      if(e.isIntersecting){
        setTimeout(()=>e.target.classList.add('visible'), i*75);
        io.unobserve(e.target);
      }
    });
  },{threshold:0.1});
  document.querySelectorAll('.fade-up').forEach(el=>io.observe(el));

  // ── Animate skill bars ──
  const skillIO = new IntersectionObserver(entries=>{
    entries.forEach(e=>{
      if(e.isIntersecting){
        e.target.querySelectorAll('.skill-fill').forEach(bar=>{
          const target = bar.dataset.width || bar.style.width;
          bar.style.width='0';
          requestAnimationFrame(()=>setTimeout(()=>{bar.style.width=target;},60));
        });
        skillIO.unobserve(e.target);
      }
    });
  },{threshold:0.2});
  document.querySelectorAll('.skills-grid').forEach(g=>skillIO.observe(g));

  // Save data-width on all skill fills for intersection reuse
  document.querySelectorAll('.skill-fill').forEach(bar=>{
    bar.dataset.width = bar.style.width;
    bar.style.width='0';
  });

})();
