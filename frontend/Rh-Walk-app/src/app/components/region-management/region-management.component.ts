import { Component, OnInit, ViewChild, AfterViewInit } from '@angular/core';
import { MatTableDataSource } from '@angular/material/table';
import { MatPaginator } from '@angular/material/paginator';
import { MatSort } from '@angular/material/sort';
import { Router } from '@angular/router';
import { MatDialog } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';
import { CommonModule } from '@angular/common';

import { AuthService } from '../../services/auth.service';
import { JobService } from '../../services/Job.service';
import { CompanyService } from '../../services/Company.service';
import { ConfirmDialogComponent } from '../confirm-dialog/confirm-dialog.component';

import { MatToolbarModule } from '@angular/material/toolbar';
import { MatButtonModule } from '@angular/material/button';
import { MatTableModule } from '@angular/material/table';
import { MatPaginatorModule } from '@angular/material/paginator';
import { MatInputModule } from '@angular/material/input';
import { MatIconModule } from '@angular/material/icon';
import { MatSortModule } from '@angular/material/sort';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  templateUrl: './Company-management.component.html',
  styleUrls: ['./Company-management.component.css'],
  imports: [
    CommonModule,
    MatToolbarModule,
    MatButtonModule,
    MatTableModule,
    MatPaginatorModule,
    MatInputModule,
    MatIconModule,
    MatSortModule
  ]
})
export class CompanyComponent implements OnInit, AfterViewInit {
  userRole = '';
  CompanysDataSource = new MatTableDataSource<any>();
  JobsDataSource = new MatTableDataSource<any>();

  displayedColumns: string[] = ['name', 'code', 'actions'];
  JobsDisplayedColumns: string[] = ['name', 'Company', 'length', 'JobCategory', 'actions'];

  @ViewChild('JobsPaginator') JobsPaginator!: MatPaginator;
  @ViewChild('CompanysPaginator') CompanysPaginator!: MatPaginator;
  @ViewChild('JobsSort') JobsSort!: MatSort;
  @ViewChild('CompanysSort') CompanysSort!: MatSort;

  constructor(
    private authService: AuthService,
    private JobService: JobService,
    private CompanyService: CompanyService,
    private router: Router,
    private dialog: MatDialog,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit(): void {
    this.userRole = this.authService.getUserRoles().join(', ') || 'Unknown';
    this.loadCompanys();
  }

  ngAfterViewInit(): void {
    this.CompanysDataSource.paginator = this.CompanysPaginator;

    this.CompanysDataSource.sort = this.CompanysSort;
  }

  goToJobs(): void {
    this.router.navigate(['/Jobs-management']);
  }

  loadCompanys(): void {
    this.CompanyService.getAllCompanys().subscribe(Companys => {
      this.CompanysDataSource.data = Companys;
      this.CompanysDataSource.sort = this.CompanysSort;
    });
  }

  applyCompanyFilter(event: Event): void {
    const value = (event.target as HTMLInputElement).value.trim().toLowerCase();
    this.CompanysDataSource.filter = value;
  }

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }

  goToUploadImage(): void {
    this.router.navigate(['/images/add']);
  }

  goToDashboard(): void {
    this.router.navigate(['/dashboard']);
  }

  addCompany(): void {
    this.router.navigate(['/Companys/add']);
  }

  editCompany(Company: any): void {
    this.router.navigate(['/Companys/edit', Company.id]);
  }

  deleteCompany(Company: any): void {
    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      data: {
        title: 'Delete Company',
        message: `Are you sure you want to delete the Company "${Company.name}"?`
      }
    });

    dialogRef.afterClosed().subscribe(confirmed => {
      if (confirmed) {
        this.CompanyService.deleteCompany(Company.id).subscribe(() => {
          this.loadCompanys();
          this.showSuccessMessage('Company deleted successfully.');
        });
      }
    });
  }

  showSuccessMessage(message: string): void {
    this.snackBar.open(message, 'Close', {
      duration: 3000,
      verticalPosition: 'top'
    });
  }
}
