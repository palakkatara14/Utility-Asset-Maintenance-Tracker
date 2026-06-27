
import { Component, OnInit, Output, EventEmitter } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
 
@Component({
  selector: 'app-add-technician',
  standalone: true,
  imports:[FormsModule, CommonModule],
  templateUrl: './add-technician.html',
  styleUrls: ['./add-technician.css']
})
export class AddTechnician implements OnInit {
  technician = { name: '', skillSet: '' };
  skillSets: string[] = [];
  isCustomSkill: boolean = false;
 
  //  Modal close karne ke liye event emitter
  @Output() close = new EventEmitter<void>();
 
  constructor(private http: HttpClient) {}
 
  ngOnInit() {
    this.loadTechnicians();
  }
 
  loadTechnicians() {
     const token=localStorage.getItem('token');
     if(!token){
      alert("You do not have access to view Technicians");
      return;
     }
     const headers= new HttpHeaders({'Authorization':`Bearer ${token}`});
    this.http.get<any[]>("http://localhost:5241/api/technicians",{headers})
      .subscribe({
        next: (data) => {
          this.skillSets = [...new Set(data.map(t => t.skillSet))];
        }
      });
  }
 
  addTechnician() {
    const token=localStorage.getItem('token');
    if(!token){
      alert("You must be logged in to add Technicians");
      return;
    }
    // const headers=new HttpHeaders({
    //   'Authorization':`Bearer ${token}`
    // });
 
    const payload = { name: this.technician.name,
      skillSet: this.technician.skillSet };
 
      if(!payload.name || !payload.skillSet){
        alert("Both Name and Skill Set are required");
        return;
      }
 
    this.http.post("http://localhost:5241/api/technicians", payload)
      .subscribe({
        next: () => {
          alert("Technician added successfully!");
          this.technician = { name: '', skillSet: '' };
          this.isCustomSkill = false;
         
          // Modal close karo aur page refresh karo taaki naya data turant dikhe
          this.close.emit();
          window.location.reload();
        }
      });
  }
 
  cancel() {
    // Sirf modal close karo, purana route change logic hata diya
    this.close.emit();
  }
 
  onSkillChange(event: any) {
    this.isCustomSkill = (event.target.value === 'Other');
    if (this.isCustomSkill) this.technician.skillSet = '';
  }
}
 