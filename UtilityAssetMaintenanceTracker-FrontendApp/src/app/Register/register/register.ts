 
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { User } from '../models/user';
import { HttpClient } from '@angular/common/http';
import { Router, RouterLink } from '@angular/router';
 
@Component({
  selector: 'app-register',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './register.html',
  styleUrl: './register.css',
})
export class Register {
    u: User = new User();
   
    constructor(private client: HttpClient, private router: Router) {}
   
    registerHandler() {

      if (!this.u.username || this.u.username.trim() === "") {
        alert("Username cannot be empty.");
        return;
      }
 

      const onlyNumbersRegex = /^\d+$/;
      if (onlyNumbersRegex.test(this.u.username.trim())) {
        alert("Username should not be only numbers.");
        return;
      }
 

      if (!this.u.password || this.u.password.trim() === "") {
        alert("Password cannot be empty.");
        return;
      }
 

      this.u.role = 'Admin';
 

      this.client.post("http://localhost:5037/api/Auth/register", this.u, { responseType: 'text' })
      .subscribe({
        next: (res) => {
          alert("Admin Registration Successful!");
          this.router.navigate(['/login']);
        },
        error: (err) => {
          alert("Registration Failed. Username might already exist.");
        }
      });
    }
}
 