import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Technician } from '../models/technician';
import { RouterLink } from "@angular/router";
import { CommonModule } from '@angular/common';
 
@Component({
  selector: 'app-show-technician',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './show-technician.html',
  styleUrls: ['./show-technician.css']  
})
export class ShowTechnician implements OnInit {
  technicians: Technician[] = [];
 
  constructor(private http: HttpClient, private cd: ChangeDetectorRef) {}
 
  ngOnInit() {
    this.loadTechnicians();
  }
 
  loadTechnicians() {
  const token=localStorage.getItem('token');
  if(!token){
    alert("You must be logged in to view technicians.");
    return;
  }
  // const headers=new HttpHeaders({
  //   'Authorization': `Bearer ${token}`
  // });
    this.http.get<Technician[]>("http://localhost:5241/api/technicians")
      .subscribe({
        next: (data) => {
          this.technicians = data;
          this.cd.detectChanges();
        },
        error: (error) => {
          alert(JSON.stringify(error));
        }
      });
  }
 
  // Delete method
  confirmDelete(id: number) {
    if (confirm("Are you sure you want to delete this technician?")) {
      const token= localStorage.getItem('token');
      if(!token){
        alert("You must be logged in to delete technicians.");
        return;
      }
      // const headers= new HttpHeaders({
      //   'Authorization':`Bearer ${token}`
      // });
      this.http.delete(`http://localhost:5241/api/technicians/${id}`)
        .subscribe({
          next: () => {
            alert("Technician deleted successfully!");
            this.loadTechnicians(); // refresh list
          },
          error: (error) => {
            alert("Error deleting technician: " + JSON.stringify(error));
          }
        });
    }
  }
}
 
 