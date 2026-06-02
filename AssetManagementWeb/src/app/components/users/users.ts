import { HttpClient } from '@angular/common/http';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { BaseChartDirective } from 'ng2-charts';
import { environment } from '../../environments/environment';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-users',
  standalone: true,
  imports: [CommonModule,FormsModule,ReactiveFormsModule],
  templateUrl: './users.html',
  styleUrl: './users.css',
})
export class Users implements OnInit{

  assetDetails: any[] = [];
  filteredAssets: any[] = [];
  searchText: string = '';
 currentPage: number = 1;;
  pageSize: number = 10;
  totalPages: number = 0;
  totalRecords: number = 0;
   loggedInUser: string = '';
  loggedInRole: string = '';

  constructor(private http: HttpClient, private cdr: ChangeDetectorRef, private router: Router) {}

  ngOnInit(): void {
     this.loggedInUser = localStorage.getItem('userName') || '';
  this.loggedInRole = localStorage.getItem('role') || '';
    this.getAssets();
  }
allUsers: any[] = [];

sortColumn: string = '';
sortDirection: 'asc' | 'desc' = 'asc';
 getAssets() {

  const url = `${environment.apiUrl}/Users/search-user?page=1&pagesize=10000`;

  this.http.get<any>(url).subscribe({
    next: (res) => {

      this.allUsers = res?.data ?? [];

      this.totalRecords = this.allUsers.length;

      this.applyFilters();

      this.cdr.detectChanges();
    },

    error: (err) => console.error(err)
  });
}
applyFilters() {

  let data = [...this.allUsers];

  // SEARCH
  const value = this.searchText.trim().toLowerCase();

  if (value) {
    data = data.filter(item =>
      item.userName?.toLowerCase().includes(value) ||
      item.userRole?.toLowerCase().includes(value) ||
      item.userStatus?.toLowerCase().includes(value)
    );
  }

  // SORT
  if (this.sortColumn) {

    data.sort((a, b) => {

      const valA = a[this.sortColumn]?.toString().toLowerCase() || '';
      const valB = b[this.sortColumn]?.toString().toLowerCase() || '';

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

    this.sortDirection =
      this.sortDirection === 'asc' ? 'desc' : 'asc';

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
  addUser()
  {
    this.router.navigate(['dashboard/add-users'])
  }
  editUser(item: any) {
  this.router.navigate(['dashboard/add-users'], {
    state: { user: item }
  });
}
deleteUser(item: any) {

  Swal.fire({
    title: 'Are you sure?',
    text: `Do you want to delete user "${item.userName}"?`,
    icon: 'warning',
    showCancelButton: true,
    confirmButtonColor: '#dc3545',
    cancelButtonColor: '#6c757d',
    confirmButtonText: 'Yes, delete it!'
  }).then((result) => {

    if (result.isConfirmed) {

      const url = `${environment.apiUrl}/Users/${item.userId}`;

      this.http.delete(url).subscribe({
        next: () => {

          Swal.fire({
            icon: 'success',
            title: 'Deleted!',
            text: 'User has been deleted successfully',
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
