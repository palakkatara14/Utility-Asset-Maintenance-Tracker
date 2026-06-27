
import { CanActivateFn } from '@angular/router';
import { inject } from '@angular/core';
import { Router } from '@angular/router';

export const techGuard: CanActivateFn = () => {

  const router = inject(Router);

  const token = localStorage.getItem('token');
  const role = localStorage.getItem('role');

  if (token && role === 'Technician') {
    return true;
  }

  else{
    alert('You have to login first!');
    router.navigate(['/login']);
    return false;
  }
};