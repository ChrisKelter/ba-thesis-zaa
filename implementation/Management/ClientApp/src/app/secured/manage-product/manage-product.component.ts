import {AfterViewInit, Component, ElementRef, OnInit, ViewChild} from '@angular/core';
import {MatTableDataSource} from '@angular/material/table';
import {Product} from '../../data/model/product';
import {ProductService} from '../../data/service/product.service';
import {MatPaginator} from '@angular/material/paginator';
import {MatSort} from '@angular/material/sort';
import {debounceTime, distinctUntilChanged, mergeAll} from 'rxjs/operators';
import {scheduled, asyncScheduler, fromEvent} from 'rxjs';
import {Paging} from '../../data/interface/Paging';
import {MatDialog, MatDialogConfig} from '@angular/material/dialog';
import {ManageProductDialogComponent, ProductDialogData} from './manage-product-dialog/manage-product-dialog.component';
import {ConfirmData, ConfirmDialogComponent} from '../../confirm-dialog/confirm-dialog.component';
import {MatSnackBar} from '@angular/material/snack-bar';
import {AssignUsersDialogComponent} from './assign-users-dialog/assign-users-dialog.component';

@Component({
  selector: 'app-manage-product',
  templateUrl: './manage-product.component.html',
  styleUrls: ['./manage-product.component.css']
})
export class ManageProductComponent implements OnInit, AfterViewInit {
  @ViewChild(MatPaginator) paginator!: MatPaginator;
  @ViewChild(MatSort) sort!: MatSort;
  @ViewChild('searchInput') searchInput!: ElementRef;

  displayedColumns = ['ClientID', 'Name', 'Action'];
  dataSource: MatTableDataSource<Product>;
  productCount = 0;
  dialogConfig = new MatDialogConfig();
  snackBarConfig = {
    duration: 3000
  };
  private paging = new Paging();


  constructor(private productService: ProductService,
              private matDialog: MatDialog,
              private snackBar: MatSnackBar) {
    this.dataSource = new MatTableDataSource<Product>();
    this.dialogConfig.width = '500px';
  }

  ngOnInit(): void {
    this.loadProducts();
  }

  ngAfterViewInit(): void {
    // initialize paging values
    this.updatePaging();


    // subscribe key up event of search input wait 500ms before send request to server
    fromEvent(this.searchInput.nativeElement, 'keyup').pipe(
        debounceTime(500),
        distinctUntilChanged()).subscribe(() => {
        this.paginator.pageIndex = 0;
        this.paging.pageNumber = 1;
        this.paging.filter = this.searchInput.nativeElement.value ?? '';
        this.loadProducts();
    });

    // after sort change rest paginator index to 0
    this.sort.sortChange.subscribe(() => this.paginator.pageIndex = 0);

    scheduled([this.paginator.page, this.sort.sortChange], asyncScheduler)
      .pipe(mergeAll()).subscribe(() => {
        this.updatePaging();
        this.loadProducts();
    });
  }

  private loadProducts(): void {
    this.productService.loadPaged(this.paging).subscribe(res => {
      this.dataSource.data = res.elements;
      this.productCount = res.count;
    }, error => {
      console.error(error);
    });
  }

  public clearInput(): void {
    this.paging.pageNumber = 1;
    this.paging.pageSize = this.paginator.pageSize;
    this.paging.sortBy = this.sort.active;
    this.paging.sortOrder = this.sort.direction;
    this.paging.filter = '';

    this.searchInput.nativeElement.value = '';
    this.loadProducts();
  }

  private updatePaging(): void {
    this.paging.pageNumber = this.paginator.pageIndex + 1;
    this.paging.pageSize = this.paginator.pageSize;
    this.paging.sortOrder = this.sort.direction;
    this.paging.sortBy = this.sort.active;
    this.paging.filter = this.searchInput.nativeElement.value ?? '';
  }

  public doOpenCreateProduct(): void {
    const data: ProductDialogData = {
      isNew: true,
    };
    this.dialogConfig.data = data;
    this.openProductDialog();
  }

  public doOpenUpdateProduct(product: Product): void {
    const data: ProductDialogData = {
      isNew: false,
      product
    };
    this.dialogConfig.data = data;
    this.openProductDialog();
  }

  private openProductDialog(): void {
    const ref = this.matDialog.open(ManageProductDialogComponent, this.dialogConfig);
    ref.afterClosed().subscribe(res => {
      if (res) {
        this.loadProducts();
      }
    });
  }

  public doOpenRemoveProduct(product: Product): void {
    const data: ConfirmData = {
      title: 'Produkt löschen',
      text: 'Wollen Sie das Produkt \'' + product.name + '\' wirklich löschen?'
    };
    const dialogConfig = new MatDialogConfig();
    dialogConfig.data = data;


    const ref = this.matDialog.open(ConfirmDialogComponent, dialogConfig);
    ref.afterClosed().subscribe(ok => {
      if (ok) {
        this.doRemoveProduct(product);
      }
    });
  }

  private doRemoveProduct(product: Product): void {
    this.productService.remove(product).subscribe(success => {
      this.snackBar.open('Produkt wurde erfolgreich gelöscht', '', this.snackBarConfig);
      this.loadProducts();
    }, error => {
      this.snackBar.open('Fehler', '', this.snackBarConfig);
    });
  }

  public doOpenAssignUsers(product: Product): void {
    this.dialogConfig.data = product;
    this.matDialog.open(AssignUsersDialogComponent, this.dialogConfig);
  }
}
