import {AfterViewInit, Component, OnInit, ViewChild} from '@angular/core';
import {MatTableDataSource} from "@angular/material/table";
import {Product} from "../../data/model/product";
import {ProductService} from "../../data/service/product.service";
import {MatPaginator} from "@angular/material/paginator";
import {MatSort} from "@angular/material/sort";
import {mergeAll} from "rxjs/operators";
import {scheduled, of, asyncScheduler} from "rxjs";

@Component({
  selector: 'app-manage-product',
  templateUrl: './manage-product.component.html',
  styleUrls: ['./manage-product.component.css']
})
export class ManageProductComponent implements OnInit, AfterViewInit {
  @ViewChild(MatPaginator) paginator!: MatPaginator;
  @ViewChild(MatSort) sort!: MatSort

  displayedColumns = ["ID", "Name"];
  dataSource: MatTableDataSource<Product>;
  productCount: number = 2;

  constructor(private productService: ProductService) {
    this.dataSource = new MatTableDataSource<Product>();
  }

  ngOnInit(): void {
    this.loadProducts();
  }

  ngAfterViewInit(): void {
    // after sort change rest paginator index to 0
    this.sort.sortChange.subscribe(() => this.paginator.pageIndex = 0);

    //
    /*
    BACKUP if experiment with scheduled is not working...
    of(this.paginator.page, this.sort.sortChange)
      .pipe(mergeAll()).subscribe(() => {
      this.loadProducts(
        this.paginator.pageIndex + 1,
        this.paginator.pageSize,
        "",
        this.sort.direction);
    });

     */


    scheduled([this.paginator.page, this.sort.sortChange], asyncScheduler).pipe(mergeAll()).subscribe(() => {
      this.loadProducts(
        this.paginator.pageIndex + 1,
        this.paginator.pageSize,
        "",
        this.sort.direction);
    });
  }

  private loadProducts(pageNumber: number = 1, pageSize: number = 1, filter: string = "", sortOrder: string = "asc"): void {
    this.productService.loadPaged(pageNumber, pageSize, filter, sortOrder).subscribe(products => {
      this.dataSource.data = products;
    });
  }
}
