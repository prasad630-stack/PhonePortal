(function($){
  function luhnCheck(num){ num=(num||'').replace(/\D/g,''); if(num.length!==15) return false; let s=0; for(let i=0;i<15;i++){ let d=parseInt(num[i],10); if(i%2===1){ d*=2; if(d>9) d-=9;} s+=d;} return (s%10)===0;}
  $.validator.addMethod('imei', function (value){ if(!value) return true; return luhnCheck(value); }, 'Invalid IMEI.');
  $.validator.unobtrusive.adapters.addBool('imei');
})(jQuery);
