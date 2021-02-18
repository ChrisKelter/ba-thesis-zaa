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
import {ConfirmData, ConfirmDialogComponent} from "../../confirm-dialog/confirm-dialog.component";
import {MatSnackBar} from "@angular/material/snack-bar";
import {AssignProductsDialogComponent} from "./assign-products-dialog/assign-products-dialog.component";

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
  snackBarConfig = {
    duration: 3000
  }
  private paging = new Paging();

  constructor(private userService: UserService,
              private matDialog: MatDialog,
              private snackBar: MatSnackBar) {
    this.dataSource = new MatTableDataSource<User>();

    this.dialogConfig.width = '500px';

  }

  ngOnInit(): void {
    this.loadUsers();
  }

  ngAfterViewInit(): void {
    // define paging variable
    this.updatePaging();

    // subscribe key up event of search input wait 500ms before send request to server
    fromEvent(this.searchInput.nativeElement, "keyup").pipe(
      debounceTime(500),
      distinctUntilChanged()).subscribe(() => {
      this.paginator.pageIndex = 0;
      this.paging.pageNumber = 1;
      this.paging.filter = this.searchInput.nativeElement.value ?? "";
      this.loadUsers();
    });

    // after sort change rest paginator index to 0
    this.sort.sortChange.subscribe(() => this.paginator.pageIndex = 0);

    scheduled([this.paginator.page, this.sort.sortChange], asyncScheduler)
      .pipe(mergeAll()).subscribe(() => {
        this.updatePaging();
        this.loadUsers();
    });
  }

  private updatePaging(): void {
    this.paging.pageNumber = this.paginator.pageIndex + 1;
    this.paging.pageSize = this.paginator.pageSize;
    this.paging.sortOrder = this.sort.direction;
    this.paging.sortBy = this.sort.active;
    this.paging.filter = this.searchInput.nativeElement.value ?? "";
  }

  private loadUsers(): void {
    this.userService.loadPaged(this.paging).subscribe(res => {
      this.userCount = res.count;
      this.dataSource.data = res.elements;
    }, error => {
      console.error(error);
    });
  }

  public clearInput(): void {
    this.paging.pageNumber = 1;
    this.paging.pageSize = this.paginator.pageSize;
    this.paging.sortBy = this.sort.active;
    this.paging.sortOrder = this.sort.direction;
    this.paging.filter = "";

    this.searchInput.nativeElement.value = "";
    this.loadUsers();
  }

  public doOpenCreateUser(): void {
    const data: UserDialogData = {
      isNew: true
    };

    this.dialogConfig.data = data;
    const ref = this.matDialog.open(ManageUserDialogComponent, this.dialogConfig);
    ref.afterClosed().subscribe(res => {
      if (res) {
        this.loadUsers();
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
        this.loadUsers();
      }
    })
  }

  public doOpenRemoveUser(user: User): void {
    const data: ConfirmData = {
      title: "Benutzer löschen",
      text: "Wollen Sie den Benutzer '" + user.username + "' wirklich löschen?"
    }
    const dialogConfig = new MatDialogConfig();
    dialogConfig.data = data;

    const ref = this.matDialog.open(ConfirmDialogComponent, dialogConfig);
    ref.afterClosed().subscribe(ok => {
      if (ok) {
        this.doRemoveUser(user);
      }
    });
  }

  private doRemoveUser(user: User) {
    this.userService.remove(user).subscribe(success => {
      this.snackBar.open("Benutzer wurde erfolgreich gelöscht", "", this.snackBarConfig);
      this.loadUsers();
    }, error => {
      this.snackBar.open("Fehler", "", this.snackBarConfig);
    });
  }

  public doOpenAssignProducts(user: User) {
    this.dialogConfig.data = user;
    const ref = this.matDialog.open(AssignProductsDialogComponent, this.dialogConfig);
  }
}

