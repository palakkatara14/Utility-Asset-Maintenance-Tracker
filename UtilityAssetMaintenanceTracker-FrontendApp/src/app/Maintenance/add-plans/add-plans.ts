import { Component, OnInit, Output, EventEmitter } from '@angular/core';
import { Plan } from '../model/plan';
import { Asset } from '../model/asset';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
 
@Component({
  selector: 'app-add-plans',
  standalone: true,
  imports: [FormsModule, CommonModule],
  templateUrl: './add-plans.html',
  styleUrl: './add-plans.css',
})
export class AddPlans implements OnInit {
  p: Plan = new Plan();
  assetList: Asset[] = [];
 
  frequencies: string[] = ['Weekly', 'Quarterly', 'Half-Yearly', 'Yearly', 'Monthly'];
 
  @Output() planAddedSuccessfully = new EventEmitter<void>();
 
  constructor(private client: HttpClient) {}
 
  ngOnInit() {
    // const token = localStorage.getItem('token');
    // const headers = new HttpHeaders({
    //   'Authorization': `Bearer ${token}`
    // });
 
    this.client.get<Asset[]>("http://localhost:5084/api/Assets").subscribe({
      next: (data: Asset[]) => {  
        this.assetList = data; //it maps incoming data array to assetList so your dropdown element can display a list of valid asset choices
      },
      error: (err) => { console.error("Error fetching assets:", err); }
    });
  }
 
  // Automatically triggers when Asset ID changes
  onAssetIdChange() {
    // Convert to number to fix the string vs number strict comparison glitch
    const selectedAsset = this.assetList.find(asset => asset.assetID === Number(this.p.assetID));
   
    if (selectedAsset) { //if match is found
      this.p.type = selectedAsset.type;  //then entire asset object saved into the temporary variable
      this.p.name = selectedAsset.name;
    } else {
      this.p.type = '';  //undefined
      this.p.name = '';
    }
  }
 
  Addplan() {
    this.client.post("http://localhost:5110/api/maintenanceplans", this.p).subscribe({
      next: (c) => {
        alert('Plan Added Successfully!');
        this.p = new Plan();
        this.planAddedSuccessfully.emit();
      },
      error: (error) => console.log(error)
    });
  }
}





