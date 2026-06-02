import { Routes } from '@angular/router';
import { DashBoard } from './components/dash-board/dash-board';
import { DashBoardDetails } from './components/dash-board-details/dash-board-details';
import { Users } from './components/users/users';
import { Categories } from './components/categories/categories';
import { Assets } from './components/assets/assets';
import { Reports } from './components/reports/reports';
import { AssignAsset } from './components/assign-asset/assign-asset';
import { ReturnAsset } from './components/return-asset/return-asset';
import { History } from './components/history/history';
import { AddAsset } from './components/add-asset/add-asset';
import { AddUsers } from './components/add-users/add-users';
import { AddCategory } from './components/add-category/add-category';
import { Login } from './components/login/login';

export const routes: Routes = [
  // ✅ DEFAULT: LOGIN FIRST
  {
    path: '',
    component: Login
  },

  // ✅ DASHBOARD LAYOUT AFTER LOGIN
  {
    path: 'dashboard',
    component: DashBoard,
    children: [
      { path: '', redirectTo: 'dashboard-details', pathMatch: 'full' },
      { path: 'dashboard-details', component: DashBoardDetails },
      { path: 'users', component: Users },
      { path: 'add-users', component: AddUsers },
      { path: 'categories', component: Categories },
      { path: 'add-category', component: AddCategory },
      { path: 'assets', component: Assets },
      { path: 'add-asset', component: AddAsset },
      { path: 'assign-assets', component: AssignAsset },
      { path: 'return-assets', component: ReturnAsset },
      { path: 'history', component: History },
      { path: 'reports', component: Reports }
    ]
  },

  // optional fallback
  { path: '**', redirectTo: '' }
];