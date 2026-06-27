import { CanActivateFn } from '@angular/router';   // Angular ko batata hai ki yeh ek Route Guard hai pehle guard 
                                                   // pehle check karega ki uske paas permission hai ya nahi.
import { inject } from '@angular/core';             // Dusri services ko use karne ke liye helper function
import { Router } from '@angular/router';            // Doosre page par redirect (navigate) karne ke liye tool
       
export const authGuard: CanActivateFn = () => {     //ek auth guard function h check krne ke liye ki route ke liye bnaya h

  const router = inject(Router);                    //idhr constructor use nhi hota inject ke liye to inject router krte h redirect krne ke liye

  const token = localStorage.getItem('token');           //when user logs in then we store token and role of it in local storage
  const role = localStorage.getItem('role');

  if (token && role === 'Admin') {
    return true;
  }

  else {
    alert('You have to login first!');

    router.navigate(['/login']);
    return false;
  }

};