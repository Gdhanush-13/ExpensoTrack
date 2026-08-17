import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-admin',
  standalone: true,
  imports: [CommonModule, MatCardModule, MatTableModule, MatButtonModule, MatIconModule, MatChipsModule, MatSnackBarModule],
  template: `
    <div class="page-header"><div><span class="page-kicker">Workspace administration</span><h1>User management</h1><p class="page-subtitle">Review access, roles, and department assignments for everyone in ExpensoTrack.</p></div></div>
    <mat-card class="panel-card"><mat-card-header><mat-card-title>Team directory</mat-card-title></mat-card-header><mat-card-content>
      <div class="loading-state" *ngIf="loading">Loading users...</div>
      <div class="error-state" *ngIf="error" role="alert">{{ error }}</div>
      <div class="table-wrap" *ngIf="!loading && !error"><table mat-table [dataSource]="users" class="full-width"><ng-container matColumnDef="id"><th mat-header-cell *matHeaderCellDef>ID</th><td mat-cell *matCellDef="let user">#{{ user.id }}</td></ng-container><ng-container matColumnDef="name"><th mat-header-cell *matHeaderCellDef>Name</th><td mat-cell *matCellDef="let user"><strong>{{ user.firstName }} {{ user.lastName }}</strong></td></ng-container><ng-container matColumnDef="email"><th mat-header-cell *matHeaderCellDef>Email</th><td mat-cell *matCellDef="let user">{{ user.email }}</td></ng-container><ng-container matColumnDef="role"><th mat-header-cell *matHeaderCellDef>Role</th><td mat-cell *matCellDef="let user"><mat-chip>{{ user.role }}</mat-chip></td></ng-container><ng-container matColumnDef="dept"><th mat-header-cell *matHeaderCellDef>Department</th><td mat-cell *matCellDef="let user">{{ user.departmentName || 'Unassigned' }}</td></ng-container><ng-container matColumnDef="actions"><th mat-header-cell *matHeaderCellDef>Actions</th><td mat-cell *matCellDef="let user"><button mat-icon-button color="warn" (click)="deleteUser(user.id, user.firstName + ' ' + user.lastName)" [attr.aria-label]="'Delete ' + user.email"><mat-icon>delete_outline</mat-icon></button></td></ng-container><tr mat-header-row *matHeaderRowDef="columns"></tr><tr mat-row *matRowDef="let row; columns: columns;"></tr></table><div class="empty-state" *ngIf="!users.length">No users found.</div></div>
    </mat-card-content></mat-card>
  `
})
export class AdminComponent implements OnInit {
  users: any[] = [];
  columns = ['id', 'name', 'email', 'role', 'dept', 'actions'];
  loading = true;
  error = '';

  constructor(private http: HttpClient, private snackBar: MatSnackBar) {}

  ngOnInit(): void { this.loadUsers(); }

  loadUsers(): void {
    this.loading = true;
    this.error = '';
    this.http.get<any[]>(`${environment.apiUrl}/users`).subscribe({ next: users => { this.users = users; this.loading = false; }, error: () => { this.error = 'User directory could not be loaded.'; this.loading = false; } });
  }

  deleteUser(id: number, name: string): void {
    if (!window.confirm(`Delete ${name}? This action cannot be undone.`)) return;
    this.http.delete(`${environment.apiUrl}/users/${id}`).subscribe({ next: () => { this.snackBar.open('User deleted', 'Close', { duration: 2500 }); this.loadUsers(); }, error: () => this.snackBar.open('Unable to delete this user', 'Close', { duration: 3500 }) });
  }
}
