import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { UserService } from '../../services/user.service';
import { User } from '../../models/user.model';
import { ConfirmationService, MessageService } from 'primeng/api';

@Component({
  selector: 'app-users-list',
  templateUrl: './users-list.html',
  styleUrls: ['./users-list.scss']
})
export class UsersListComponent implements OnInit {
  users: User[] = [];
  loading = true;
  error = '';

  constructor(
    private userService: UserService,
    private router: Router,
    private confirmationService: ConfirmationService,
    private messageService: MessageService
  ) {}

  ngOnInit(): void {
    this.loadUsers();
  }

  loadUsers(): void {
    this.loading = true;
    this.error = '';
    this.userService.getAllUsers().subscribe({
      next: (users) => {
        this.users = users;
        this.loading = false;
      },
      error: (err) => {
        this.error = 'Failed to load users. Please try again.';
        this.loading = false;
        console.error('Error loading users:', err);
      }
    });
  }

  viewUser(userId: string): void {
    this.router.navigate(['/users', userId]);
  }

  editUser(user: User): void {
    // TODO: Implement edit dialog
    this.messageService.add({
      severity: 'info',
      summary: 'Edit User',
      detail: `Edit functionality for ${user.firstName} ${user.lastName} coming soon!`
    });
  }

  showAddUserDialog(): void {
    // TODO: Implement add user dialog
    this.messageService.add({
      severity: 'info',
      summary: 'Add User',
      detail: 'Add user functionality coming soon!'
    });
  }

  confirmDelete(userId: string): void {
    const user = this.users.find(u => u.id === userId);
    this.confirmationService.confirm({
      message: `Are you sure you want to delete ${user?.firstName} ${user?.lastName}?`,
      header: 'Delete Confirmation',
      icon: 'pi pi-exclamation-triangle',
      accept: () => {
        this.deleteUser(userId);
      }
    });
  }

  deleteUser(userId: string): void {
    this.userService.deleteUser(userId).subscribe({
      next: () => {
        this.messageService.add({
          severity: 'success',
          summary: 'Success',
          detail: 'User deleted successfully'
        });
        this.loadUsers();
      },
      error: (err) => {
        this.messageService.add({
          severity: 'error',
          summary: 'Error',
          detail: 'Failed to delete user'
        });
        console.error('Error deleting user:', err);
      }
    });
  }
}
