import { HttpClient } from '@angular/common/http';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { environment } from '../../environments/environment';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-assets',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './assets.html',
  styleUrl: './assets.css',
})
export class Assets implements OnInit {

  assetDetails: any[] = [];
  filteredAssets: any[] = [];

  searchText: string = '';

  // PAGINATION
  currentPage: number = 1;
  pageSize: number = 10;
  totalPages: number = 0;
  totalRecords: number = 0;
  allAssets: any[] = [];
loggedInUser: string = '';
  loggedInRole: string = '';


sortColumn: string = '';
sortDirection: 'asc' | 'desc' = 'asc';

  constructor(private http: HttpClient, private cdr: ChangeDetectorRef, private router: Router) {}

  ngOnInit(): void {
    this.loggedInUser = localStorage.getItem('userName') || '';
  this.loggedInRole = localStorage.getItem('role') || '';
    this.getAssets();
  }

 getAssets() {

  const url = `${environment.apiUrl}/AssetManagement/search-asset?page=1&pagesize=10000`;

  this.http.get<any>(url).subscribe({
    next: (res) => {

      this.allAssets = res?.data ?? [];

      this.applyFilters();

      this.cdr.detectChanges();
    },

    error: (err) => console.error(err)
  });
}
applyFilters() {

  let data = [...this.allAssets];

  // SEARCH
  const value = this.searchText.trim().toLowerCase();

  if (value) {
    data = data.filter(item =>
      item.assetName?.toLowerCase().includes(value) ||
      item.categoryName?.toLowerCase().includes(value) ||
      item.assetStatus?.toLowerCase().includes(value)
    );
  }

  // SORT
  if (this.sortColumn) {

    data.sort((a, b) => {

      let valA = a[this.sortColumn];
      let valB = b[this.sortColumn];

      // date handling
      if (this.sortColumn === 'purchaseDate') {
        valA = new Date(valA).getTime();
        valB = new Date(valB).getTime();
      }

      // number handling
      if (this.sortColumn === 'price') {
        valA = Number(valA);
        valB = Number(valB);
      }

      if (valA < valB) return this.sortDirection === 'asc' ? -1 : 1;
      if (valA > valB) return this.sortDirection === 'asc' ? 1 : -1;

      return 0;
    });
  }

  // PAGINATION
  this.totalRecords = data.length;
  this.totalPages = Math.ceil(this.totalRecords / this.pageSize);

  const start = (this.currentPage - 1) * this.pageSize;
  const end = start + this.pageSize;

  this.filteredAssets = data.slice(start, end);
}
isSearched: boolean = false;

onSearch() {
  this.currentPage = 1;
  this.applyFilters();
}
  changePage(page: number) {

  if (page < 1 || page > this.totalPages) return;

  this.currentPage = page;

  this.applyFilters();
}
sortData(column: string) {

  if (this.sortColumn === column) {
    this.sortDirection = this.sortDirection === 'asc' ? 'desc' : 'asc';
  } else {
    this.sortColumn = column;
    this.sortDirection = 'asc';
  }

  this.applyFilters();
}
  getPages(): (number | string)[] {
    const pages: (number | string)[] = [];

    const total = this.totalPages;
    const current = this.currentPage;

    if (total <= 7) {
      for (let i = 1; i <= total; i++) {
        pages.push(i);
      }
    } else {
      pages.push(1);

      if (current > 3) pages.push('...');

      const start = Math.max(2, current - 1);
      const end = Math.min(total - 1, current + 1);

      for (let i = start; i <= end; i++) {
        pages.push(i);
      }

      if (current < total - 2) pages.push('...');

      pages.push(total);
    }

    return pages;
  }
  getToRecord(): number {
  return Math.min(this.currentPage * this.pageSize, this.totalRecords);
}
  trackById(index: number, item: any) {
    return item.assetId;
  }
  addAsset()
  {
    this.router.navigate(['dashboard/add-asset'])
  }
  updateAsset(item: any) {
  this.router.navigate(['dashboard/add-asset'], {
    state: { asset: item }
  });
}
deleteAsset(item: any) {

  Swal.fire({
    title: 'Are you sure?',
    text: `Do you want to delete Asset "${item.assetName}"?`,
    icon: 'warning',
    showCancelButton: true,
    confirmButtonColor: '#dc3545',
    cancelButtonColor: '#6c757d',
    confirmButtonText: 'Yes, delete it!'
  }).then((result) => {

    if (result.isConfirmed) {

      const url = `${environment.apiUrl}/AssetManagement/${item.assetId}`;

      this.http.delete(url).subscribe({
        next: () => {

          Swal.fire({
            icon: 'success',
            title: 'Deleted!',
            text: 'Asset has been deleted successfully',
            confirmButtonColor: '#3b5bfd'
          });

          // 🔥 refresh list after delete
          this.getAssets();
        },

        error: (err) => {
          Swal.fire({
            icon: 'error',
            title: 'Delete Failed',
            text: err.error?.message || 'Something went wrong'
          });
        }
      });
    }
  });
}
}