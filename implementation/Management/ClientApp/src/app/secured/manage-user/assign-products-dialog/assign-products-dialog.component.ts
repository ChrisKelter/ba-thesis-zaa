import {Component, Inject, OnInit} from '@angular/core';
import {MAT_DIALOG_DATA, MatDialogRef} from '@angular/material/dialog';
import {User} from '../../../data/model/user';
import {ProductService} from '../../../data/service/product.service';
import {MatTableDataSource} from '@angular/material/table';
import {Product} from '../../../data/model/product';
import {SelectionModel} from '@angular/cdk/collections';
import { Observable, forkJoin } from 'rxjs';
import {UserService} from '../../../data/service/user.service';
import {MatSnackBar} from '@angular/material/snack-bar';

@Component({
  selector: 'app-assign-products-dialog',
  templateUrl: './assign-products-dialog.component.html',
  styleUrls: ['./assign-products-dialog.component.css']
})
export class AssignProductsDialogComponent implements OnInit {
  displayedColumns: string[] = ['select', 'name'];
  dataSource = new MatTableDataSource<Product>();
  selection = new SelectionModel<Product>(true, []);
  filterValue = undefined;
  snackBarConfig = {
    duration: 3000
  };

  constructor(private dialogRef: MatDialogRef<AssignProductsDialogComponent>,
              @Inject(MAT_DIALOG_DATA) public user: User,
              private productService: ProductService,
              private userService: UserService,
              private snackBar: MatSnackBar) { }

  ngOnInit(): void {
    this.loadProducts();
  }

  private loadProducts(): void {
    const allProductsSub = this.productService.all();
    const userProductsSub = this.userService.products(this.user);

    forkJoin([allProductsSub, userProductsSub]).subscribe(res => {
      this.dataSource.data = res[0];
      this.dataSource.data
        .filter(p => res[1].findIndex(up => up.id === p.id) >= 0)
        .forEach(p => this.selection.toggle(p));
    }, error => {
      console.error(error);
    });


    /*this.productService.all().subscribe(all => {
      this.dataSource.data = all;
      this.dataSource.data
        .filter(p => this.user.products.findIndex(up => up.id === p.id) >= 0)
        .forEach(p => this.selection.toggle(p))
    }, error => {
      console.error(error);
    })*/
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
    this.userService.assignProducts(this.user, this.selection.selected).subscribe(success => {
      this.snackBar.open('Produkte erfolgreich zugewiesen.', '', this.snackBarConfig);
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
