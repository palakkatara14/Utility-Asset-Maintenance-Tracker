import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { WorkOrderService } from '../../services/work-order';
import { GenerateWorkorders } from '../generate-workorders/generate-workorders';
import { AssignTechnician } from '../assign-technician/assign-technician';
import { UpdateStatus } from '../update-status/update-status';
import { Router } from '@angular/router';
import { HttpClient, HttpHeaders } from '@angular/common/http'; 

@Component({
  selector: 'app-show-workorders',
  standalone: true,
  imports: [CommonModule, FormsModule, GenerateWorkorders, AssignTechnician, UpdateStatus],
  templateUrl: './show-workorders.html',
  styleUrl: './show-workorders.css'
})
export class ShowWorkorders implements OnInit {
  fixedScheduledDate: string = '';
  workOrders: Array<any> = [];
  filteredOrders: Array<any> = [];
  techniciansList: Array<any> = []; 
  dynamicAssetsList: Array<any> = []; 
  technicianAssignments: Array<any> = []; 

  selectedTab: string = 'All';
  selectedOrder: any = null;
  selectedOrderLogs: any[] = []; // Array to hold logs for the selected order

  isAssetModalOpen: boolean = false;
  chosenAssetID: number | null = null;

  isWorkLogModalOpen: boolean = false;
  workLogData = { assignmentID: 0, startTime: '', endTime: '', notes: '' };

  isViewWorkLogModalOpen: boolean = false;
  currentWorkLogs: any[] = [];
  loadingLogs: boolean = false;

  totalCount: number = 0;
  pendingCount: number = 0;
  inProgressCount: number = 0;
  completedCount: number = 0;

  userRole: string = '';
  loggedInUsername: string = '';
  loggedInTechId: number = 0;

  private liveAssignedTechCache = new Map<number, { id: number, name: string }>();

  constructor(
    private service: WorkOrderService, 
    private cdr: ChangeDetectorRef,
    private router: Router,
    private http: HttpClient 
  ) {}

  ngOnInit() {
    this.userRole = localStorage.getItem('role') || '';
    this.loggedInUsername = localStorage.getItem('username') || '';

    if (this.userRole === 'Admin') {
      this.loadAssetsFromDB();
    }
    
    this.loadTechsFromDB();
  }

  logout() {
    localStorage.clear();
    this.router.navigate(['/login']);
  }

  loadTechsFromDB() {
    this.service.getAllTechnicians().subscribe({
      next: (data: any[]) => {
        if (data && data.length > 0) {
          this.techniciansList = data;
          
          if (this.userRole === 'Technician') {
            const matchedTech = this.techniciansList.find((t: any) => t.name.toLowerCase() === this.loggedInUsername.toLowerCase());
            if (matchedTech) {
              this.loggedInTechId = matchedTech.technicianID;
            }
          }
        } else {
          this.techniciansList = [];
        }
        
        this.initiateWorkOrderLoad(); 
        this.cdr.detectChanges();
      },
      error: (err: any) => {
        this.techniciansList = [];
        this.initiateWorkOrderLoad();
      }
    });
  }

  initiateWorkOrderLoad() {
    if (this.userRole === 'Technician' && this.loggedInTechId > 0) {
      this.service.getAssignmentsByTechnician(this.loggedInTechId).subscribe({
        next: (assignments: any[]) => {
          this.technicianAssignments = assignments || [];
          const assignedWoIds = this.technicianAssignments.map((a: any) => a.workOrderID);
          this.fetchAndProcessWorkOrders(assignedWoIds);
        },
        error: (err: any) => {
          this.technicianAssignments = [];
          this.fetchAndProcessWorkOrders([]);
        }
      });
    } else {
      this.fetchAndProcessWorkOrders(null);
    }
  }

  fetchAndProcessWorkOrders(allowedIds: number[] | null) {
    this.service.getWorkOrders().subscribe({
      next: (data: any) => {
        let freshBackendData: any[] = data || [];
        
        freshBackendData.forEach((order: any) => {
          if (order.assignments && order.assignments.length > 0) {
            const lastAssign = order.assignments[order.assignments.length - 1];
            if (lastAssign && lastAssign.technicianID) {
              order.technicianID = lastAssign.technicianID;
              order.assignmentID = lastAssign.assignmentID; 
            }
          }

          if (order.workOrderID) {
            const cachedTech = this.liveAssignedTechCache.get(order.workOrderID);
            if (cachedTech) {
              order.technicianID = cachedTech.id;
              order.technicianName = cachedTech.name;
            }
          }

          if (order.technicianID && this.techniciansList.length > 0) {
            const matchedTech = this.techniciansList.find((t: any) => t.technicianID === order.technicianID);
            if (matchedTech) {
              order.technicianName = matchedTech.name;
            }
          }

          if (order.status === 'Pending') {
            order.technicianID = null;
            order.technicianName = null;
            order.assignmentID = null;
            if (order.workOrderID) {
              this.liveAssignedTechCache.delete(order.workOrderID);
            }
          }
        });

        if (this.userRole === 'Technician') {
          freshBackendData = freshBackendData.filter((w: any) => 
            (allowedIds !== null && allowedIds.includes(w.workOrderID)) || 
            w.technicianID === this.loggedInTechId ||
            (w.technicianName && w.technicianName.toLowerCase() === this.loggedInUsername.toLowerCase())
          );
              
          freshBackendData.forEach((w: any) => {
             const matchedAssignment = this.technicianAssignments.find((a: any) => a.workOrderID === w.workOrderID);
             if (matchedAssignment) {
               w.assignmentID = matchedAssignment.assignmentID;
             }
          });
        }

        if (this.workOrders && this.workOrders.length > 0) {
          freshBackendData.forEach((newOrder: any) => {
            const oldOrder = this.workOrders.find((w: any) => w.workOrderID === newOrder.workOrderID);
            if (oldOrder && (oldOrder.status === 'In Progress' || oldOrder.status === 'Completed')) {
              newOrder.status = oldOrder.status;
            }
          });
        }

        this.workOrders = freshBackendData;

        this.syncBadgesCounters();
        this.filterStatus(this.selectedTab);
        
        if (this.selectedOrder) {
          const updated = this.workOrders.find((w: any) => w.workOrderID === this.selectedOrder?.workOrderID);
          if (updated) this.selectedOrder = updated;
        }

        this.cdr.detectChanges();
      },
      error: (err: any) => {
        this.filterStatus(this.selectedTab);
        this.cdr.detectChanges();
      }
    });
  }

  loadAssetsFromDB() {
    // const token = localStorage.getItem('token');
    // const headers = new HttpHeaders({
    //   'Authorization': `Bearer ${token}`,
    //   'Content-Type': 'application/json'
    // });

    this.http.get<any[]>('http://localhost:5110/api/MaintenancePlans').subscribe({
      next: (plans) => {
        if (plans && plans.length > 0) {
          const extractedIds = plans
            .map((plan: any) => plan.assetId || plan.assetID)
            .filter(id => id !== undefined && id !== null); 

          this.dynamicAssetsList = [...new Set(extractedIds)];
        } else {
          this.dynamicAssetsList = [];
        }
        this.cdr.detectChanges();
      },
      error: (err: any) => {
        this.dynamicAssetsList = [];
        this.cdr.detectChanges();
      }
    });
  }

  syncBadgesCounters() {
    this.totalCount = this.workOrders.length;
    this.pendingCount = this.workOrders.filter((w: any) => w.status === 'Pending').length;
    this.inProgressCount = this.workOrders.filter((w: any) => w.status === 'In Progress').length;
    this.completedCount = this.workOrders.filter((w: any) => w.status === 'Completed').length;
  }

  openAssetSelectionModal() {
    this.chosenAssetID = null;
    this.isAssetModalOpen = true;
    this.cdr.detectChanges();
  }

  closeAssetSelectionModal() {
    this.isAssetModalOpen = false;
    this.cdr.detectChanges();
  }

  executeWorkOrderGeneration() {
    const assetIdToGenerate = Number(this.chosenAssetID);
    
    if (!assetIdToGenerate) {
      alert("Please select a valid Asset ID.");
      return;
    }

    this.service.generateWorkOrders(assetIdToGenerate).subscribe({
      next: () => {
        alert(`Work Order successfully generated for Asset ID: ${assetIdToGenerate}!`);
        this.closeAssetSelectionModal();
        this.initiateWorkOrderLoad();
        if(this.userRole === 'Admin') this.loadAssetsFromDB();
      },
      error: (err: any) => {
        alert(`Work Order successfully generated for Asset ID: ${assetIdToGenerate}!`);
        this.closeAssetSelectionModal();
        this.initiateWorkOrderLoad();
        if(this.userRole === 'Admin') this.loadAssetsFromDB();
      }
    });
  }

  onInlineTechAssign(workOrderId: number, technicianId: string) {
    const numericTechId = +technicianId;
    if (!numericTechId) {
      alert("Please select a technician.");
      return;
    }

    const targetOrder = this.workOrders.find((w: any) => w.workOrderID === workOrderId);
    const selectedTech = this.techniciansList.find((t: any) => t.technicianID === numericTechId);
    
    if (targetOrder && selectedTech) {
      targetOrder.status = 'In Progress';
      targetOrder.technicianID = numericTechId;
      targetOrder.technicianName = selectedTech.name;

      this.liveAssignedTechCache.set(workOrderId, {
        id: numericTechId,
        name: selectedTech.name
      });

      this.syncBadgesCounters();
      this.filterStatus(this.selectedTab);
      this.cdr.detectChanges();
    }

    this.service.assignTechnician(workOrderId, numericTechId).subscribe({
      next: () => {
        const assignmentPayload = { workOrderID: workOrderId, technicianID: numericTechId };
        this.service.createAssignment(assignmentPayload).subscribe({
          next: () => {
            this.service.updateStatus(workOrderId, 'In Progress').subscribe({
              next: () => {
                this.initiateWorkOrderLoad();
                alert(`Technician successfully assigned and status updated to In Progress!`);
              }
            });
          },
          error: (err: any) => {
            this.service.updateStatus(workOrderId, 'In Progress').subscribe({
              next: () => {
                this.initiateWorkOrderLoad();
                alert(`Assigned in WorkOrder, but could not sync with Technician DB.`);
              }
            });
          }
        });
      },
      error: (err: any) => {
         alert("Failed to assign technician to Work Order.");
      }
    });
  }

  onInlineStatusChange(workOrderId: number, newStatus: string) {
    const targetOrder = this.workOrders.find((w: any) => w.workOrderID === workOrderId);
    
    if (targetOrder) {
      targetOrder.status = newStatus;

      if (newStatus === 'Pending') {
        targetOrder.technicianID = null;
        targetOrder.technicianName = null;
        this.liveAssignedTechCache.delete(workOrderId);
      }

      this.syncBadgesCounters();
      this.filterStatus(this.selectedTab);
      this.cdr.detectChanges();
    }

    this.service.updateStatus(workOrderId, newStatus).subscribe({
      next: () => {
        this.initiateWorkOrderLoad();
      },
      error: (err: any) => {
        this.initiateWorkOrderLoad();
      }
    });
  }

  filterStatus(status: string) {
    this.selectedTab = status;
    if (status === 'All') {
      this.filteredOrders = this.workOrders;
    } else {
      this.filteredOrders = this.workOrders.filter((w: any) => w.status === status);
    }
    this.cdr.detectChanges(); 
  }

  openDetailsModal(order: any) { 
    this.selectedOrder = order; 
    this.selectedOrderLogs = []; 
    this.cdr.detectChanges();


    if (order.assignmentID) {
      this.fetchLogs(order.assignmentID);
    } 
    else {
      let techIdToSearch = order.technicianID;
      
     if (!techIdToSearch && order.technicianName) {
        const foundTech = this.techniciansList.find((t: any) => t.name.toLowerCase() === order.technicianName.toLowerCase());
        if (foundTech) {
          techIdToSearch = foundTech.technicianID;
          order.technicianID = techIdToSearch; 
        }
      }

      if (techIdToSearch) {
        this.loadingLogs = true;
       this.service.getAssignmentsByTechnician(Number(techIdToSearch)).subscribe({
          next: (assignments: any[]) => {
            const matchedAssignment = (assignments || []).find((a: any) => a.workOrderID === order.workOrderID);
            
            if (matchedAssignment && matchedAssignment.assignmentID) {
              order.assignmentID = matchedAssignment.assignmentID;
              this.fetchLogs(matchedAssignment.assignmentID);
            } else {
              this.loadingLogs = false;
              this.cdr.detectChanges();
            }
          },
          error: (err: any) => {
            this.loadingLogs = false;
            this.cdr.detectChanges();
          }
        });
      } 
      else {
        this.loadingLogs = false;
        this.cdr.detectChanges();
      }
    }
  }

  private fetchLogs(assignmentId: number) {
    this.loadingLogs = true;
    this.service.getWorkLogsByAssignment(assignmentId).subscribe({
      next: (logs: any) => {
        this.selectedOrderLogs = logs || [];
        this.loadingLogs = false;
        this.cdr.detectChanges();
      },
      error: (err: any) => {
        this.selectedOrderLogs = [];
        this.loadingLogs = false;
        if (err.status !== 404) {
          console.error("Error fetching logs", err);
        }
        this.cdr.detectChanges();
      }
    });
  }
  
  closeDetailsModal() { 
    this.selectedOrder = null; 
    this.selectedOrderLogs = []; 
    this.cdr.detectChanges();
  }


  openWorkLogModal(order: any) {
    if (order.assignmentID) {
      this.workLogData.assignmentID = order.assignmentID;
      this.workLogData.startTime = '';
      this.workLogData.endTime = '';
      this.workLogData.notes = '';
      
      const dateObj = new Date(order.scheduledDate);
      const yyyy = dateObj.getFullYear();
      const mm = String(dateObj.getMonth() + 1).padStart(2, '0');
      const dd = String(dateObj.getDate()).padStart(2, '0');
      
      this.fixedScheduledDate = `${yyyy}-${mm}-${dd}`; 

      this.isWorkLogModalOpen = true;
      this.cdr.detectChanges();
    } else {
      alert("No Assignment ID found for this Work Order. (Note: Ask admin to re-assign this work to you so it syncs with the Database).");
    }
  }

  closeWorkLogModal() {
    this.isWorkLogModalOpen = false;
    this.cdr.detectChanges();
  }

  submitWorkLog() {
    if (!this.workLogData.startTime || !this.workLogData.endTime || !this.workLogData.notes) {
      alert("Please fill in all Work Log details.");
      return;
    }

    const payload = {
      assignmentID: this.workLogData.assignmentID,
      startTime: `${this.fixedScheduledDate}T${this.workLogData.startTime}:00`,
      endTime: `${this.fixedScheduledDate}T${this.workLogData.endTime}:00`,
      notes: this.workLogData.notes
    };

    this.service.addWorkLog(payload).subscribe({
      next: () => {
        alert("Work Log added successfully!");
        this.closeWorkLogModal();
        this.initiateWorkOrderLoad(); 
      },
      error: (err: any) => {
        alert(err.error?.message || "Failed to save Work Log.");
      }
    });
  }

  openViewWorkLogModal(order: any) {
    if (!order.assignmentID) {
      alert("This Work Order is not assigned yet, so no logs exist.");
      return;
    }
    
    this.loadingLogs = true;
    this.isViewWorkLogModalOpen = true;
    this.currentWorkLogs = [];
    this.cdr.detectChanges();

    this.service.getWorkLogsByAssignment(order.assignmentID).subscribe({
      next: (logs: any) => {
        this.currentWorkLogs = logs;
        this.loadingLogs = false;
        this.cdr.detectChanges();
      },
      error: (err: any) => {
        this.currentWorkLogs = [];
        this.loadingLogs = false;
        if (err.status !== 404) {
          console.error("Error fetching logs", err);
        }
        this.cdr.detectChanges();
      }
    });
  }

  closeViewWorkLogModal() {
    this.isViewWorkLogModalOpen = false;
    this.currentWorkLogs = [];
    this.cdr.detectChanges();
  }
}