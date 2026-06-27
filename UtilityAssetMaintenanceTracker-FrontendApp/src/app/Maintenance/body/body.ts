import { Component } from '@angular/core';
import { RouterLink, RouterOutlet } from '@angular/router'; 
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { AddPlans } from '../add-plans/add-plans'; 
import { UpdatePlan } from '../update-plan/update-plan';
import { AddTask } from '../add-task/add-task';

@Component({
  selector: 'app-body',
  standalone: true,
  imports: [RouterLink, RouterOutlet, FormsModule, CommonModule, AddPlans, UpdatePlan, AddTask], 
  templateUrl: './body.html',
  styleUrl: './body.css',
})

//automatcially binds search input box to capture the numerical plan id user inputs
export class Body {
  searchId: string = '';
  //model toggle buttons
    //when true thenn respective modal window appears overt the screen.when false,they vanish
  
  showModal: boolean = false;
  showUpdateModal: boolean = false;
  showAddTaskModal: boolean = false;


    // store planid number selected by user before opening the update or task modals
  planIdToUpdate!: number;
  planIdForTask!: number;

  constructor(private router: Router) {}

  executeSearch() {
    this.router.navigate(['/admin-dashboard/maintenance/get-plans'], {
      queryParams: { pid: this.searchId || null }
    });
  }

    // Add Plan Methods
  //when create plan is clicked it toggles the flag to true to show popup form on screen

  openCreatePlanModal() { this.showModal = true; }
  closeModal() { this.showModal = false; }   //when you click x then toggle false and popup disappear

  //saving and refreshing success
  onPlanAdded() {
    this.showModal = false;   //popup disappears
    this.refreshDashboardList();  // reload list of plans in the background so new plans instantly opens on screen without refreshing manually
  }

  openUpdatePlanModal(planId: number) {
    this.planIdToUpdate = planId;
    this.showUpdateModal = true;
  }
  closeUpdateModal() { this.showUpdateModal = false; }
  onPlanUpdated() {
    this.showUpdateModal = false;
    this.refreshDashboardList();
  }

  openAddTaskModal(planId: number) {
    this.planIdForTask = planId;
    this.showAddTaskModal = true;
  }
  closeAddTaskModal() { this.showAddTaskModal = false; }
  onTaskAdded() {
    this.showAddTaskModal = false;
    this.refreshDashboardList();
  }

  private refreshDashboardList() {
    this.router.navigate(['/admin-dashboard/maintenance/get-plans'], { 
      queryParams: { refresh: Date.now() }, 
      queryParamsHandling: 'merge'   //to keep the old parameters and mixes with new ones when you refresh your search screen exactly stays on planid
    });
  }
}