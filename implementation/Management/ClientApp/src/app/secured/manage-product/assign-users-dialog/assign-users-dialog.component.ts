import {Component, Inject, OnInit} from '@angular/core';
import {MatTableDataSource} from '@angular/material/table';
import {Product} from '../../../data/model/product';
import {SelectionModel} from '@angular/cdk/collections';
import {MAT_DIALOG_DATA, MatDialogRef} from '@angular/material/dialog';
import {User} from '../../../data/model/user';
import {ProductService} from '../../../data/service/product.service';
import {UserService} from '../../../data/service/user.service';
import {MatSnackBar} from '@angular/material/snack-bar';
import {forkJoin} from 'rxjs';

@Component({
  selector: 'app-assign-users-dialog',
  templateUrl: './assign-users-dialog.component.html',
  styleUrls: ['./assign-users-dialog.component.css']
})
export class AssignUsersDialogComponent implements OnInit {
  displayedColumns: string[] = ['select', 'username', 'name'];
  dataSource = new MatTableDataSource<User>();
  selection = new SelectionModel<User>(true, []);
  filterValue = undefined;
  snackBarConfig = {
    duration: 3000
  };

  constructor(private dialogRef: MatDialogRef<AssignUsersDialogComponent>,
              @Inject(MAT_DIALOG_DATA) public product: Product,
              private productService: ProductService,
              private userService: UserService,
              private snackBar: MatSnackBar) { }

  ngOnInit(): void {
    this.loadUsers();

    this.dataSource.filterPredicate = (data, filter) => {
      const name = data.firstName + ' ' + data.lastName;
      return name.trim().toLocaleLowerCase().indexOf(filter) >= 0 || data.username.trim().toLocaleLowerCase().indexOf(filter) >= 0;
    };
  }

  private loadUsers(): void {
    const allUsersSub = this.userService.all();
    const allUserProductsSub = this.productService.users(this.product);

    forkJoin([allUsersSub, allUserProductsSub]).subscribe(res => {
      this.dataSource.data = res[0];
      this.dataSource.data
        .filter(p => res[1].findIndex(up => up.id === p.id) >= 0)
        .forEach(p => this.selection.toggle(p));
    }, error => {
      console.error(error);
    });
  }

  public isAllSelected(): boolean {
    return this.selection.selected.length === this.dataSource.data.length;
  }

  public masterToggle(): void {
    this.isAllSelected() ?
      this.selection.clear() :
      this.dataSource.data.forEach(p => this.selection.select(p));
  }

  public doSave(): void {
    this.productService.assignUsers(this.product, this.selection.selected).subscribe(success => {
      this.snackBar.open('Benutzer erfolgreich zugewiesen.', '', this.snackBarConfig);
      this.dialogRef.close(true);
    }, error => {
      this.snackBar.open('Fehler: Speichern fehlgeschlagen');
    });
  }

  public applyFilter(event: Event): void {
    const filterValue = (event.target as HTMLInputElement).value;
    this.dataSource.filter = filterValue.trim().toLowerCase();
  }

  public clearFilter(): void {
    this.dataSource.filter = '';
    this.filterValue = undefined;
  }
}
