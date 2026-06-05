import { Routes } from '@angular/router';
import { LoginComponent } from './components/login/login.component';
import { RegisterComponent } from './components/register/register.component';
import { DashboardComponent } from './components/dashboard/dashboard.component';
import { JobsComponent } from './components/Jobs/Jobs.component';
import { CompanysComponent } from './components/Companys/Companys.component';
import { ImagesComponent } from './components/images/images.component';
import { authGuard } from './guards/auth.guard';
import { roleGuard } from './guards/role.guard';



export const routes: Routes = [
  { path: 'login', component: LoginComponent },
  { path: 'register', component: RegisterComponent },

  { path: 'dashboard', component: DashboardComponent, canActivate: [authGuard], children: [
    { path: 'images', component: ImagesComponent, canActivate: [roleGuard], data: { expectedRoles: ['Writer'] } },
  ]},

  // Add/Edit Job Routes
  { path: 'Jobs/add', component: JobsComponent, canActivate: [authGuard, roleGuard], data: { expectedRoles: ['Writer'] } },
  { path: 'Jobs/edit/:id', component: JobsComponent, canActivate: [authGuard, roleGuard], data: { expectedRoles: ['Writer'] } },

  // Add/Edit Company Routes
  { path: 'Companys/add', component: CompanysComponent, canActivate: [authGuard, roleGuard], data: { expectedRoles: ['Writer'] } },
  { path: 'Companys/edit/:id', component: CompanysComponent, canActivate: [authGuard, roleGuard], data: { expectedRoles: ['Writer'] } },

  // Add/Edit Images Routes
  { path: 'images/add', component: ImagesComponent, canActivate: [authGuard, roleGuard], data: { expectedRoles: ['Writer'] } },
  { path: 'images/edit/:id', component: ImagesComponent, canActivate: [authGuard, roleGuard], data: { expectedRoles: ['Writer'] } },

  // Default redirect
  {
    path: 'Company-management',
    loadComponent: () => import('./components/Company-management/Company-management.component').then(m => m.CompanyComponent)
  },

  { path: '', redirectTo: 'login', pathMatch: 'full' },
  { path: '**', redirectTo: 'login' }
];
