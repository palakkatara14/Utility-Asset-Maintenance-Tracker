
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { Plan } from '../model/plan';
import { CommonModule } from '@angular/common';
import { RouterLink, ActivatedRoute } from '@angular/router';
import { DeleteTaskComponent } from '../delete-task/delete-task';
import { Body } from '../body/body';
 
@Component({
  selector: 'app-get-plans',
  standalone: true, // Make sure this matches your environment setup
  imports: [CommonModule, DeleteTaskComponent],
  templateUrl: './get-plans.html',
  styleUrl: './get-plans.css',
})
export class Getplans implements OnInit {
  allplan: Array<Plan> = [];          
  displayedPlans: Array<Plan> = [];  
 
  constructor(
    private c: HttpClient,
    private cd: ChangeDetectorRef,
    private route: ActivatedRoute,
    private parentBody: Body
  ) {}
 
  ngOnInit() {
    // Query params ko bahar listen karenge.
    // Jab bhi 'refresh' ya 'pid' change hoga, ye API se fresh data lekar aayega.
    this.route.queryParams.subscribe(params => {
      const pid = params['pid'];
      this.loadAllPlans(pid);
    });
  }
 
  // Ab ye method directly parameter accept karega filter karne ke liye
  loadAllPlans(pid?: string) {
    // const token = localStorage.getItem('token');
    // const headers = new HttpHeaders({
    //   'Authorization': `Bearer ${token}`
    // });
 
    this.c.get<Array<Plan>>("http://localhost:5110/api/MaintenancePlans").subscribe({
      next: (response) => {
        this.allplan = response;
 
        // Agar search box mein koi ID dali hai toh filter karo, nahi toh saare plans dikhao
        if (pid) {
          this.displayedPlans = this.allplan.filter(p => p.planID?.toString() === pid.trim());
        } else {
          this.displayedPlans = this.allplan;
        }
       
        this.cd.detectChanges(); // UI ko force refresh karne ke liye
      },
      error: (error) => {
        alert("Error fetching items: " + JSON.stringify(error));
      }
    });
  }
 
  goToUpdatePage(planId: number) {
    this.parentBody.openUpdatePlanModal(planId);
  }
 
  openAddTaskPopup(planId: number) {
    this.parentBody.openAddTaskModal(planId);
  }
 
  handleTaskDeleted(currentPlan: Plan, deletedTaskId: number) {
    if (currentPlan && currentPlan.tasks) {
      currentPlan.tasks = currentPlan.tasks.filter(task => task.taskID !== deletedTaskId);
      this.cd.detectChanges();
    }
  }
}
