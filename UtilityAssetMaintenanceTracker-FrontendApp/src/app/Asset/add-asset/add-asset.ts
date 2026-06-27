import { HttpClient, HttpHeaders } from '@angular/common/http';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { Asset } from '../models/asset';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
 
@Component({
  selector: 'app-add-asset',
  imports: [FormsModule],
  templateUrl: './add-asset.html',
  styleUrl: './add-asset.css',
})
export class AddAsset implements OnInit {
  a: Asset = new Asset();
  assetTypes: string[] = [];
  newAssetType: string = '';
  today!: string ;
 
  constructor(private client: HttpClient, private router: Router, private cd: ChangeDetectorRef) {}
 
  ngOnInit() {
    this.a.locations = [{
      region: "",
      siteCode: ""
    }];
 
    const now= new Date();
    this.today= now .toISOString().slice(0,16);
 
    this.fetchAssetTypesFromDB();
    this.cd.detectChanges();
  }
 
  fetchAssetTypesFromDB() {
    // const token = localStorage.getItem('token');
    // const headers = new HttpHeaders({
    //   'Authorization': `Bearer ${token}`
    // });
 
    this.client.get<Array<Asset>>("http://localhost:5084/api/Assets")
      .subscribe({
        next: (data) => {
          if (data && data.length > 0) {
            const rawTypes = data.map(asset => asset.type);
            const uniqueDBTypes = Array.from(new Set(rawTypes.filter(type => type && type.trim() !== '' && type !== 'Other')));
           
            this.assetTypes = uniqueDBTypes;
            this.cd.detectChanges();
          }
        },
        error: (err) => {
          console.error("Database error:", err);
        }
      });
  }
 
  addNewAssetType() {
    const trimmed = this.newAssetType.trim();
    if (trimmed) {
      if (!this.assetTypes.includes(trimmed)) {
        this.assetTypes.push(trimmed);
      }
      this.a.type = trimmed;
      this.newAssetType = '';
      this.cd.detectChanges();
    }
  }
 
  handleAddClick() {
    if(!this.a.name?.trim()){
      alert("Asset Name is required");
      return;
    }
    if (this.a.type === 'Other') {
        if (this.newAssetType.trim() !== '') {
            this.a.type = this.newAssetType.trim();
        } else {
            alert("Please enter the New Asset Type name!");
            return;
        }
    }
 
    if (!this.a.type || this.a.type === '') {
        alert("Please select or enter an Asset Type!");
        return;
    }
    if(!this.a.installationDate){
      alert("Installation Date is required");
      return;
    }
    if(new Date(this.a.installationDate)>new Date()){
      alert("Installation Date cannot be in the future!");
      return;
    }
   if(!this.a.locations[0].region?.trim()){
    alert("Region is required");
    return;
   }
   if(!this.a.locations[0].siteCode?.trim()){
    alert("Site Code is required!");
    return;
   }
 
    // const token = localStorage.getItem('token');
    // const headers = new HttpHeaders({
    //   'Authorization': `Bearer ${token}`
    // });
 
    this.client.post("http://localhost:5084/api/Assets", this.a)
      .subscribe({
        next: () => {
          this.a = new Asset();
          this.ngOnInit();
          alert("Asset Added Successfully");
          this.router.navigate(['/admin-dashboard/show-asset']);
          this.cd.detectChanges();
        },
        error: (err) => {
          console.error(err);
          alert("Failed to add asset. Please try again.");
        }
      });
  }
}
 



