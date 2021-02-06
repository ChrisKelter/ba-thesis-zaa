import {AfterViewInit, Component, ElementRef, OnInit, ViewChild} from '@angular/core';
import {Paging} from "../../data/interface/Paging";
import {asyncScheduler, fromEvent, scheduled} from "rxjs";
import {debounceTime, distinctUntilChanged, mergeAll} from "rxjs/operators";
import {MatPaginator} from "@angular/material/paginator";
import {MatSort} from "@angular/material/sort";
import {UserService} from "../../data/service/user.service";
import {MatTableDataSource} from "@angular/material/table";
import {User} from "../../data/model/user";

@Component({
  selector: 'app-manage-user',
  templateUrl: './manage-user.component.html',
  styleUrls: ['./manage-user.component.css']
})
export class ManageUserComponent implements OnInit, AfterViewInit {
  @ViewChild(MatPaginator) paginator!: MatPaginator;
  @ViewChild(MatSort) sort!: MatSort
  @ViewChild('searchInput') searchInput!: ElementRef;

  displayedColumns = ["ID", "Name"];
  dataSource: MatTableDataSource<User>;
  productCount: number = 0;

  constructor(private userService: UserService) {
    this.dataSource = new MatTableDataSource<User>();
  }

  ngOnInit(): void {
    this.loadUsersCount();
    this.loadUsers();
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
      this.loadUsersCount(paging.filter);
      this.loadUsers(paging);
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
      this.loadUsers(paging);
    });
  }

  private loadUsers(paging?: Paging): void {
    this.userService.loadPaged(paging ?? new Paging()).subscribe(users => {
      this.dataSource.data = users;
    }, error => {
      console.error(error);
    });
  }

  private loadUsersCount(filter?: string) {
    this.userService.countAll(filter).subscribe(res => {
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
    this.loadUsers(paging);
    this.loadUsersCount();
  }
}
