import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { NgApexchartsModule } from 'ng-apexcharts';
import { DashboardService } from '../../core/services/dashboard.service';

@Component({
  selector: 'app-reports',
  standalone: true,
  imports: [CommonModule, MatCardModule, MatTableModule, NgApexchartsModule],
  template: `
    <div class="page-header"><div><span class="page-kicker">Financial intelligence</span><h1>Reports</h1><p class="page-subtitle">Compare department spend and identify the people and teams driving activity.</p></div></div>
    <div class="error-state" *ngIf="error" role="alert">{{ error }}</div>
    <div class="loading-state" *ngIf="loading">Loading reports...</div>
    <div class="card-grid" *ngIf="!loading">
      <mat-card class="panel-card"><mat-card-header><mat-card-title>Department summary</mat-card-title></mat-card-header><mat-card-content><div class="table-wrap"><table mat-table [dataSource]="deptData" class="full-width"><ng-container matColumnDef="name"><th mat-header-cell *matHeaderCellDef>Department</th><td mat-cell *matCellDef="let d">{{ d.departmentName }}</td></ng-container><ng-container matColumnDef="total"><th mat-header-cell *matHeaderCellDef>Total</th><td mat-cell *matCellDef="let d">{{ d.totalAmount | currency }}</td></ng-container><ng-container matColumnDef="avg"><th mat-header-cell *matHeaderCellDef>Average</th><td mat-cell *matCellDef="let d">{{ d.averageAmount | currency }}</td></ng-container><ng-container matColumnDef="count"><th mat-header-cell *matHeaderCellDef>Count</th><td mat-cell *matCellDef="let d">{{ d.totalExpenses }}</td></ng-container><ng-container matColumnDef="budget"><th mat-header-cell *matHeaderCellDef>Budget</th><td mat-cell *matCellDef="let d">{{ d.budgetLimit | currency }}</td></ng-container><tr mat-header-row *matHeaderRowDef="deptColumns"></tr><tr mat-row *matRowDef="let row; columns: deptColumns;"></tr></table><div class="empty-state" *ngIf="!deptData.length">No department data available.</div></div></mat-card-content></mat-card>
      <mat-card class="panel-card"><mat-card-header><mat-card-title>Top spenders</mat-card-title></mat-card-header><mat-card-content><div class="table-wrap"><table mat-table [dataSource]="topSpenders" class="full-width"><ng-container matColumnDef="name"><th mat-header-cell *matHeaderCellDef>Name</th><td mat-cell *matCellDef="let s">{{ s.fullName }}</td></ng-container><ng-container matColumnDef="dept"><th mat-header-cell *matHeaderCellDef>Department</th><td mat-cell *matCellDef="let s">{{ s.departmentName }}</td></ng-container><ng-container matColumnDef="total"><th mat-header-cell *matHeaderCellDef>Total spent</th><td mat-cell *matCellDef="let s">{{ s.totalSpent | currency }}</td></ng-container><ng-container matColumnDef="count"><th mat-header-cell *matHeaderCellDef>Count</th><td mat-cell *matCellDef="let s">{{ s.expenseCount }}</td></ng-container><tr mat-header-row *matHeaderRowDef="spenderColumns"></tr><tr mat-row *matRowDef="let row; columns: spenderColumns;"></tr></table><div class="empty-state" *ngIf="!topSpenders.length">No spending data available.</div></div></mat-card-content></mat-card>
    </div>
  `
})
export class ReportsComponent implements OnInit {
  deptData: any[] = [];
  topSpenders: any[] = [];
  deptColumns = ['name', 'total', 'avg', 'count', 'budget'];
  spenderColumns = ['name', 'dept', 'total', 'count'];
  loading = true;
  error = '';

  constructor(private dashboardService: DashboardService) {}

  ngOnInit(): void {
    let completed = 0;
    const finish = () => { completed += 1; this.loading = completed < 2; };
    this.dashboardService.getDepartmentSummary().subscribe({ next: data => { this.deptData = data; finish(); }, error: () => { this.error = 'Department report could not be loaded.'; finish(); } });
    this.dashboardService.getTopSpenders(10).subscribe({ next: data => { this.topSpenders = data; finish(); }, error: () => { this.error = 'Spender report could not be loaded.'; finish(); } });
  }
}
