import {AfterViewInit, Component, ElementRef, OnInit, ViewChild} from '@angular/core';
import {Paging} from "../../data/interface/Paging";
import {asyncScheduler, fromEvent, scheduled} from "rxjs";
import {debounceTime, distinctUntilChanged, mergeAll} from "rxjs/operators";
import {MatPaginator} from "@angular/material/paginator";
import {MatSort} from "@angular/material/sort";
import {UserService} from "../../data/service/user.service";
import {MatTableDataSource} from "@angular/material/table";
import {User} from "../../data/model/user";
import {MatDialog, MatDialogConfig} from "@angular/material/dialog";
import {ManageUserDialogComponent, UserDialogData} from "./manage-user-dialog/manage-user-dialog.component";

@Component({
  selector: 'app-manage-user',
  templateUrl: './manage-user.component.html',
  styleUrls: ['./manage-user.component.css']
})
export class ManageUserComponent implements OnInit, AfterViewInit {
  @ViewChild(MatPaginator) paginator!: MatPaginator;
  @ViewChild(MatSort) sort!: MatSort
  @ViewChild('searchInput') searchInput!: ElementRef;

  displayedColumns = ["UserName", "LastName", "Action"];
  dataSource: MatTableDataSource<User>;
  userCount: number = 0;
  dialogConfig = new MatDialogConfig();

  constructor(private userService: UserService,
              private matDialog: MatDialog) {
    this.dataSource = new MatTableDataSource<User>();

  }

  ngOnInit(): void {
    this.loadUsersCount();
    this.loadUsers();
  }

  ngAfterViewInit(): void {
    // define paging variable
    let paging = this.determinePaging();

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
      paging = this.determinePaging();
      this.loadUsers(paging);
    });
  }

  private determinePaging(): Paging {
    const paging = new Paging()
    paging.pageNumber = this.paginator.pageIndex + 1;
    paging.pageSize = this.paginator.pageSize;
    paging.sortOrder = this.sort.direction;
    paging.sortBy = this.sort.active;
    paging.filter = this.searchInput.nativeElement.value ?? "";
    return paging;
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
      this.userCount = res;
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

  public doOpenCreateUser(): void {
    const data: UserDialogData = {
      isNew: true
    };

    this.dialogConfig.data = data;
    const ref = this.matDialog.open(ManageUserDialogComponent, this.dialogConfig);
    ref.afterClosed().subscribe(res => {
      if (res) {
        const paging = this.determinePaging();
        this.loadUsers(paging);
        this.loadUsersCount(paging.filter);
      }
    })
  }

  public doOpenUpdateUser(user: User): void {
    const data: UserDialogData = {
      isNew: false,
      user: user
    };
    this.dialogConfig.data = data;

    const ref = this.matDialog.open(ManageUserDialogComponent, this.dialogConfig);
    ref.afterClosed().subscribe(res => {
      if (res) {
        const paging = this.determinePaging();
        this.loadUsers(paging);
        this.loadUsersCount(paging.filter);
      }
    })
  }
}

