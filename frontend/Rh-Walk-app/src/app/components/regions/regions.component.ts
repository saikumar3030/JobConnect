import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { CompanyService } from '../../services/Company.service';
import { CommonModule } from '@angular/common';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar'; // <-- Added this

@Component({
  selector: 'app-Companys',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatSnackBarModule // <-- Import MatSnackBarModule here
  ],
  templateUrl: './Companys.component.html',
  styleUrls: ['./Companys.component.css']
})
export class CompanysComponent implements OnInit {
  CompanyForm!: FormGroup;
  isEditMode = false;
  CompanyId!: string;
  CompanyMessage: string = ''; // Better to have this as string for type safety

  constructor(
    private fb: FormBuilder,
    private CompanyService: CompanyService,
    private router: Router,
    private route: ActivatedRoute,
    private snackBar: MatSnackBar // <-- Inject MatSnackBar here
  ) {}

  ngOnInit(): void {
    this.CompanyForm = this.fb.group({
      name: ['', Validators.required],
      code: ['', Validators.required],
      CompanyImageUrl: ['']
    });

    this.route.paramMap.subscribe(params => {
      const id = params.get('id');
      if (id) {
        this.isEditMode = true;
        this.CompanyId = id;
        this.loadCompany(id);
      }
    });
  }

  loadCompany(id: string): void {
    this.CompanyService.getCompanyById(id).subscribe(Company => {
      this.CompanyForm.patchValue({
        name: Company.name,
        code: Company.code,
        CompanyImageUrl: Company.CompanyImageUrl
      });
    });
  }

  onSubmit(): void {
    if (this.CompanyForm.invalid) {
      this.CompanyMessage = 'Please correct the errors in the form.';
      return;
    }

    const CompanyData = this.CompanyForm.value;

    if (this.isEditMode) {
      this.CompanyService.updateCompany(this.CompanyId, CompanyData).subscribe({
        next: () => {
          this.CompanyMessage = '';
          this.snackBar.open('Company updated successfully!', 'Close', {
            duration: 3000,
            verticalPosition: 'top',
            horizontalPosition: 'center'
          });
          this.router.navigate(['//Company-management'], { state: { successMessage: 'Company updated successfully!' } });
        },
        error: (err) => {
          console.error('Update failed:', err);
          this.CompanyMessage = 'Failed to update Company. Please try again.';
          this.snackBar.open('Failed to update Company.', 'Close', {
            duration: 4000,
            verticalPosition: 'top',
            horizontalPosition: 'center'
          });
        }
      });
    } else {
      this.CompanyService.addCompany(CompanyData).subscribe({
        next: () => {
          this.CompanyMessage = '';
          this.snackBar.open('Company added successfully!', 'Close', {
            duration: 3000,
            verticalPosition: 'top',
            horizontalPosition: 'center'
          });
          this.router.navigate(['//Company-management'], { state: { successMessage: 'Company added successfully!' } });
        },
        error: (err) => {
          console.error('Add failed:', err);
          this.CompanyMessage = 'Failed to add Company. Please try again.';
          this.snackBar.open('Failed to add Company.', 'Close', {
            duration: 4000,
            verticalPosition: 'top',
            horizontalPosition: 'center'
          });
        }
      });
    }
  }

  goBack(): void {
    this.router.navigate(['/dashboard']);
  }
}
