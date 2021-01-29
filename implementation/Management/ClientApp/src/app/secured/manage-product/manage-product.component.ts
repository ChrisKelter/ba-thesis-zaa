import {AfterViewInit, Component, ElementRef, OnInit, ViewChild} from '@angular/core';
import {MatTableDataSource} from "@angular/material/table";
import {Product} from "../../data/model/product";
import {ProductService} from "../../data/service/product.service";
import {MatPaginator} from "@angular/material/paginator";
import {MatSort} from "@angular/material/sort";
import {debounceTime, distinctUntilChanged, mergeAll} from "rxjs/operators";
import {scheduled, asyncScheduler, fromEvent} from "rxjs";
import {Paging} from "../../data/interface/Paging";

@Component({
  selector: 'app-manage-product',
  templateUrl: './manage-product.component.html',
  styleUrls: ['./manage-product.component.css']
})
export class ManageProductComponent implements OnInit, AfterViewInit {
  @ViewChild(MatPaginator) paginator!: MatPaginator;
  @ViewChild(MatSort) sort!: MatSort
  @ViewChild('searchInput') searchInput!: ElementRef;

  displayedColumns = ["ID", "Name"];
  dataSource: MatTableDataSource<Product>;
  productCount: number = 0;


  constructor(private productService: ProductService) {
    this.dataSource = new MatTableDataSource<Product>();
  }

  ngOnInit(): void {
    this.loadProductsCount();
    this.loadProducts();
  }

  ngAfterViewInit(): void {
    // define paging variable
    const paging = new Paging();
    paging.pageNumber = this.paginator.pageIndex + 1;
    paging.pageSize = this.paginator.pageSize;
    paging.sortBy = this.sort.active;
    paging.sortOrder = this.sort.direction;
    paging.filter = this.searchInput.nativeElement.vaule ?? "";

    // subscribe key up event of search input wait 500ms before send request to server
    fromEvent(this.searchInput.nativeElement, "keyup").pipe(
        debounceTime(500),
        distinctUntilChanged()).subscribe(() => {
        this.paginator.pageIndex = 0;
        paging.pageNumber = 1;
        paging.filter = this.searchInput.nativeElement.value ?? "";
        this.loadProductsCount(paging.filter);
        this.loadProducts(paging);
    });

    // after sort change rest paginator index to 0
    this.sort.sortChange.subscribe(() => this.paginator.pageIndex = 0);

    scheduled([this.paginator.page, this.sort.sortChange], asyncScheduler)
      .pipe(mergeAll()).subscribe(() => {
        paging.pageNumber = this.paginator.pageIndex + 1;
        paging.pageSize = this.paginator.pageSize;
        paging.sortOrder = this.sort.direction;
        paging.sortBy = this.sort.active;
        paging.filter = this.searchInput.nativeElement.vaule ?? "";
        this.loadProducts(paging);
    });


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
  }

  private loadProducts(paging?: Paging): void {
    this.productService.loadPaged(paging ?? new Paging()).subscribe(products => {
      this.dataSource.data = products;
    });
  }

  private loadProductsCount(filter?: string) {
    this.productService.countAll(filter).subscribe(res => {
      this.productCount = res;
    }, error => {
      console.error(error);
    });
  }

  public clearInput(): void {
    const paging = new Paging();
    paging.pageNumber = 1;
    paging.pageSize = this.paginator.pageSize;
    paging.sortBy = this.sort.active;
    paging.sortOrder = this.sort.direction;
    paging.filter = "";

    this.searchInput.nativeElement.value = "";
    this.loadProducts(paging);
    this.loadProductsCount();
  }
}
