import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { ChartConfiguration } from 'chart.js';
import { BaseChartDirective } from 'ng2-charts';
import { environment } from '../../environments/environment';

@Component({
  selector: 'app-dash-board-details',
  standalone: true,
  imports: [BaseChartDirective,CommonModule,FormsModule,ReactiveFormsModule],
  templateUrl: './dash-board-details.html',
  styleUrl: './dash-board-details.css',
})
export class DashBoardDetails implements OnInit{
  loggedInUser: string = '';
  loggedInRole: string = '';
  constructor(private http:HttpClient, private cdr: ChangeDetectorRef){}
  ngOnInit() : void{
  this.loggedInUser = localStorage.getItem('userName') || '';
  this.loggedInRole = localStorage.getItem('role') || '';
  this.getTotalAssets();
  this.getAvailableAsset();
  this.getTotalUsers();
  this.getTotalCategory();
  this.getAssetsByCategory(); 
  this.getRecentAssignments();
  this.getAssetDetails();

}

  // ✅ PIE CHART
  public pieChartType = 'pie' as const;
  categoryData: any[] = [];

  public pieChartData: ChartConfiguration<'pie'>['data'] = {
 // labels: ['Available', 'Assigned', 'Maintenance', 'Retired'],
  datasets: [{
    data: [0, 0, 0],
    backgroundColor: ['#43e97b', '#fa709a', '#858796']
  }]
};
updateBarChart(data: any[]) {
  if (!data || data.length === 0) return;

  // remove "Total"
  const filtered = data.filter(x => x.categoryName !== 'Total');

  // take first 3 categories
  const top3 = filtered.slice(0, 3);

  // find Others (if exists in API)
  const othersItem = filtered.find(x => x.categoryName === 'Others');

  const labels: string[] = [];
  const values: number[] = [];

  // add first 3 categories
  top3.forEach(item => {
    labels.push(item.categoryName);
    values.push(item.total);
  });

  // add Others at end
  if (othersItem) {
    labels.push('Others');
    values.push(othersItem.total);
  }

  // update chart
  this.barChartData = {
    labels: labels,
    datasets: [
      {
        label: 'Assets',
        data: values,
        backgroundColor: ['#4facfe', '#43e97b', '#fa709a', '#f6c23e'],
        borderRadius: 8,
        barThickness: 25
      }
    ]
  };
}
getAssetsByCategory() {
  this.http.get<any>(`${environment.apiUrl}/Reports/assets-by-category`)
    .subscribe({
      next: (res) => {
        if (res.success) {
          this.updateBarChart(res.data);
        }
        this.cdr.detectChanges(); 
      },
      error: (err) => {
        console.log(err);
      }
      
    });
}
  // ✅ BAR CHART
  public barChartType = 'bar' as const;

  public barChartData: ChartConfiguration<'bar'>['data'] = {
  labels: ['Laptop', 'Monitor', 'Keyboard', 'Mouse'],
  datasets: [{
    label: 'Assets',
    data: [50, 30, 20, 15],
    backgroundColor: [
      '#4facfe',
      '#43e97b',
      '#fa709a',
      '#f6c23e'
    ],
    borderRadius: 8,     
    barThickness: 25      
  }]
};

  public barChartOptions: ChartConfiguration<'bar'>['options'] = {
  responsive: true,
  maintainAspectRatio: false,
  plugins: {
    legend: { display: false }
  },
  scales: {
    x: {
      grid: {
        display: false   
      },
      ticks: {
        color: '#666'
      }
    },
    y: {
      grid: {
        color: '#eee'  
      },
      ticks: {
        stepSize: 10,
        color: '#666'
      }
    }
  }
};
totalAssets: number = 0;
availableAsset : number = 0;
assignedAsset : number = 0;
totalUsers : number = 0;
totalCategories : number = 0;
repairedAsset : number = 0;

getTotalAssets()
{
  this.http.get<any>(`${environment.apiUrl}/Reports/TotalAssets`).subscribe({
    next:(res) =>{
    //  console.log(res);
      this.totalAssets = res.totalAsset;
     // console.log(this.totalAssets);
        this.cdr.detectChanges(); 
    },
    error:(err) =>{
      console.log(err);
    }
  });
}
getAvailableAsset()
{
  this.http.get<any>(`${environment.apiUrl}/Reports/asset-status-summary`).subscribe({
    next: (res) => {
     // console.log(res);
      this.availableAsset = res.available || 0;
      this.assignedAsset = res.assigned || 0;
      this.repairedAsset = res.repaired || 0;
     // console.log(this.repairedAsset);
      // ✅ Update Pie Chart Dynamically
      this.pieChartData = {
      //  labels: ['Available', 'Assigned', 'Maintenance', 'Retired'],
        datasets: [
          {
            data: [
              this.availableAsset,
              this.assignedAsset,
            //  0, // Maintenance
              this.repairedAsset  // Repaired
            ],
            backgroundColor: [
              '#43e97b',
              '#fa709a',
             // '#f6c23e',
              '#858796'
            ]
          }
        ]
      };
         this.cdr.detectChanges(); 
    },

    error: (err) => {
      console.log(err);
    }
  });
}
getTotalUsers()
{
  this.http.get<any>(`${environment.apiUrl}/Reports/get-total-user`).subscribe({
    next : (res) =>{
    //  console.log(res);
      this.totalUsers = res.userCount;
         this.cdr.detectChanges(); 
    }
  })
}
getTotalCategory()
{
  this.http.get<any>(`${environment.apiUrl}/Reports/get-total-category`).subscribe({
    next : (res) => {
      //console.log(res);
      this.totalCategories = res.userCategory;
         this.cdr.detectChanges(); 
    }
  })
}
userName : string = '';
productName : string = '';
assignedDate : Date = new Date();
assetStatus : string = '';
assignments: any[] = [];
getRecentAssignments()
{
 this.http.get<any>(`${environment.apiUrl}/Reports/AssetAssignmentHistory`)
  .subscribe({
    next: (res) => {

    //  console.log(res);

      // handle array safely + show only 4 records
      if (Array.isArray(res)) {
        this.assignments = res.slice(0, 4);
      } 
      else if (res?.data && Array.isArray(res.data)) {
        this.assignments = res.data.slice(0, 4);
      } 
      else {
        this.assignments = [res].slice(0, 4);
      }
         this.cdr.detectChanges(); 
    }
  });
}
assetDetails : any[] =[];
getAssetDetails()
{
  this.http.get<any>(`${environment.apiUrl}/AssetManagement`).subscribe({
    next : (res) =>{
        this.assetDetails = res.data;
           this.cdr.detectChanges(); 
       // console.log(this.assetDetails);
    }
  })
}
}