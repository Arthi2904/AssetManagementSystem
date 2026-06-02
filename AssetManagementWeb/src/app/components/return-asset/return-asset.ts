import { HttpClient } from '@angular/common/http';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { environment } from '../../environments/environment';
import Swal from 'sweetalert2';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';

@Component({
  selector: 'app-return-asset',
  imports: [CommonModule, FormsModule, ReactiveFormsModule],
  templateUrl: './return-asset.html',
  styleUrl: './return-asset.css',
})
export class ReturnAsset implements OnInit {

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

  const url = `${environment.apiUrl}/AssignAsset/search-return-asset`;

  this.http.get<any>(url).subscribe({
    next: (res) => {

      this.allAssets = res?.data ?? [];
      this.filteredAssets = [...this.allAssets]; 

     //console.log(this.allAssets);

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

assignAsset(item: any) {

  const payload = {
    assetId: item.assetId,
    createdBy: 'Admin'
  };

  this.http.post(
    `${environment.apiUrl}/AssignAsset/return`,
    payload
  ).subscribe({
    next: (res: any) => {

      Swal.fire({
        icon: 'success',
        title: 'Success',
        text: res.message || 'Asset Returned successfully',
        confirmButtonColor: '#28a745'
      });

      this.getAssets();
    },

    error: (err) => {

      Swal.fire({
        icon: 'error',
        title: 'Error',
        text: err.error?.message || 'Something went wrong',
        confirmButtonColor: '#dc3545'
      });
    }
  });
}
}