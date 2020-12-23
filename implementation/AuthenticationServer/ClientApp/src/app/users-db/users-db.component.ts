import { error } from '@angular/compiler/src/util';
import { Component, OnInit } from '@angular/core';
import { User } from '../data/model/user';
import { UserService } from '../data/service/user.service';

@Component({
  selector: 'app-users-db',
  templateUrl: './users-db.component.html',
  styleUrls: ['./users-db.component.css']
})
export class UsersDbComponent implements OnInit {
  public users: User[] = [];

  constructor(private userService: UserService) { }

  ngOnInit() {
    this.userService.allUsers().subscribe(res => this.users = res);
  }

}
