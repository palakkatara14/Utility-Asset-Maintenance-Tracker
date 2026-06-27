import { HttpClient } from '@angular/common/http';
import { Component } from '@angular/core';
import { User } from '../models/user';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule, CommonModule,RouterLink],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class Login {
  u: User = new User();
  selectedRole: string = 'Admin';
  result: any;

  constructor(private client: HttpClient, private router: Router) {}

  loginHandler() {
    if (this.selectedRole === 'Admin') {
      this.client.post("http://localhost:5037/api/Auth/login", this.u)
        .subscribe({
          next: (res: any) => {
            this.result = res;

            localStorage.setItem("token", this.result.token);
            localStorage.setItem("role", 'Admin');
            localStorage.setItem("username", this.u.username); 

            if (this.result.token && this.result.role === 'Admin') {
              alert('Welcome! Admin')
              this.router.navigate(['/admin-dashboard/show-asset']);
            }
          },
          error: (err) => {
            console.error(err);
            alert("Admin Login Failed. Please check credentials.");
          }
        });
    } 

    else if (this.selectedRole === 'Technician') {
      
      if (!this.u.username || this.u.username.trim() === '') {
        alert("Please enter your Technician Name to login.");
        return;
      }


      this.client.get<any[]>("http://localhost:5241/api/technicians").subscribe({
        next: (techs) => {

          const matchedTech = techs.find(t => t.name.toLowerCase() === this.u.username.trim().toLowerCase());
          
          if (matchedTech) {

            localStorage.setItem("role", 'Technician');
            localStorage.setItem("username", matchedTech.name);
            localStorage.setItem("technicianId", matchedTech.technicianID.toString());
            

            localStorage.setItem("token", "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9uYW1lIjoiVGVjaCIsImh0dHA6Ly9zY2hlbWFzLm1pY3Jvc29mdC5jb20vd3MvMjAwOC8wNi9pZGVudGl0eS9jbGFpbXMvcm9sZSI6IlRlY2huaWNpYW4iLCJleHAiOjE3ODc2ODIzMDYsImlzcyI6IkF1dGhTZXJ2aWNlIiwiYXVkIjoiQWxsU2VydmljZXMifQ.rtuz5c3PMSjDkKGtsb9YUC2gJgE0cE9ZzqmzsMraGlA");

            alert(`Welcome back, ${matchedTech.name}!`);
            this.router.navigate(['/technician-dashboard']);
          } else {
            alert("Technician not found! Please ask Admin to register you first.");
          }
        },
        error: (err) => {
          console.error(err);
          alert("Could not connect to Technician database.");
        }
      });
    }
  }
}