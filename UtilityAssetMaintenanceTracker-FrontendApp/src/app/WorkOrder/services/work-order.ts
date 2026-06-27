import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { WorkOrder } from '../models/workorder';
import { HttpClient, HttpHeaders } from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})
export class WorkOrderService {
  private baseUrl = 'http://localhost:5062/api/workorders';
  private assetUrl = 'http://localhost:5062/api/Asset'; 
  private techUrl = 'http://localhost:5241/api/technicians'; 
  private assignmentUrl = 'http://localhost:5241/api/assignments';
  private workLogUrl = 'http://localhost:5241/api/worklogs'; 

  constructor(private client: HttpClient) {}

  // private getHeaders(): HttpHeaders {
  //   const token = localStorage.getItem('token') || ''; 
  //   return new HttpHeaders({
  //     'Authorization': `Bearer ${token}`,
  //     'Content-Type': 'application/json'
  //   });
  // }

  getWorkOrders(): Observable<WorkOrder[]> {
    return this.client.get<WorkOrder[]>(this.baseUrl);
  }

  getAllAssets(): Observable<any[]> {
    return this.client.get<any[]>(this.assetUrl);
  }

  generateWorkOrders(assetId: number): Observable<string> {
    return this.client.post(`${this.baseUrl}/generate/${assetId}`, {}, {
      responseType: 'text'
    });
  }

  assignTechnician(id: number, technicianId: number): Observable<any> {
    return this.client.post(`${this.baseUrl}/${id}/assign`, { technicianId });
  }

  updateStatus(id: number, status: string): Observable<any> {
    return this.client.put(`${this.baseUrl}/${id}/status`, { status });
  }

  getAllTechnicians(): Observable<any[]> {
    return this.client.get<any[]>(this.techUrl);
  }

  getAssignmentsByTechnician(technicianId: number): Observable<any[]> {
    return this.client.get<any[]>(`${this.assignmentUrl}/bytechnician/${technicianId}`);
  }

  addWorkLog(logData: any): Observable<any> {
    return this.client.post(this.workLogUrl, logData);
  }

  createAssignment(assignmentData: any): Observable<any> {
    return this.client.post(this.assignmentUrl, assignmentData);
  }

  getWorkLogsByAssignment(assignmentId: number): Observable<any[]> {
    return this.client.get<any[]>(`${this.workLogUrl}/byassignment/${assignmentId}`);
  }
}