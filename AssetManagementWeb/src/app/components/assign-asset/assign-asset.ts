import { HttpClient } from '@angular/common/http';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { environment } from '../../environments/environment';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-assign-asset',
  imports: [CommonModule, FormsModule, ReactiveFormsModule],
  templateUrl: './assign-asset.html',
  styleUrl: './assign-asset.css',
})
export class AssignAsset implements OnInit{

  assetDetails: any[] = [];
  filteredAssets: any[] = [];
  searchText: string = '';
  currentPage: number = 1;
  pageSize: number = 10;
  totalPages: number = 0;
  totalRecords: number = 0;
  allAssets: any[] = [];
 loggedInUser: string = '';
  loggedInRole: string = '';

  constructor(private http: HttpClient, private cdr: ChangeDetectorRef, private router: Router) {}

  ngOnInit(): void {
      this.loggedInUser = localStorage.getItem('userName') || '';
  this.loggedInRole = localStorage.getItem('role') || '';
    this.getAssets();
  }

 getAssets() {

  const url = `${environment.apiUrl}/AssignAsset/search-assign-asset`;

  this.http.get<any>(url).subscribe({
    next: (res) => {

      this.allAssets = res?.data ?? [];
      this.filteredAssets = [...this.allAssets]; 

    //  console.log(this.allAssets);

      this.applyFilters();

      this.cdr.detectChanges();
    },

    error: (err) => console.error(err)
  });
}
applyFilters() {
  const value = this.searchText.trim().toLowerCase();

  if (!value) {
    this.filteredAssets = [...this.allAssets];
    return;
  }

  this.filteredAssets = this.allAssets.filter(item =>
    item.assetName?.toLowerCase().includes(value)
  );
}
showAssignPopup = false;

selectedAsset: any = null;

assignForm = {
  userId: '',
  assetId : 0,
  returnedDate: ''
};
assignAsset(item: any) {
  this.selectedAsset = item;

  this.assignForm = {
    userId: '',
    assetId : 0,
    returnedDate: ''
  };

  this.showAssignPopup = true;
}
closePopup() {
  this.showAssignPopup = false;
}
submitAssign() {

  const payload = {
    userId: this.assignForm.userId,
    assetId: this.selectedAsset.assetId,
    returnedDate: this.assignForm.returnedDate,
    createdBy: "Admin"
  };

  //console.log("Assign Payload:", payload);

  this.http.post(
    `${environment.apiUrl}/AssignAsset/assign`,
    payload
  ).subscribe({
    next: (res: any) => {

      Swal.fire({
        icon: 'success',
        title: 'Success',
        text: res.message || 'Asset Assigned successfully',
        confirmButtonColor: '#28a745'
      });

      this.showAssignPopup = false;
      this.getAssets();
    },

    error: (err) => {

      Swal.fire({
        icon: 'error',
        title: 'Error',
        text: err.error?.message || 'Something went wrong',
        confirmButtonColor: '#dc3545'
      });

      console.error(err);
    }
  });
}
}