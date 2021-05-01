import { Component, OnInit } from '@angular/core';
import {AuthenticationService} from '../auth/authentication.service';
import {OAuthService, OAuthStorage} from 'angular-oauth2-oidc';
import {User} from '../data/model/user';
import {Router} from '@angular/router';
import {UserService} from "../data/service/user.service";
import {MatSnackBar} from "@angular/material/snack-bar";

@Component({
  selector: 'app-secured',
  templateUrl: './secured.component.html',
  styleUrls: ['./secured.component.css']
})
export class SecuredComponent implements OnInit {
  currentUser?: User;

  constructor(private authenticationService: AuthenticationService,
              private snackBar: MatSnackBar,
              private userService: UserService,
              private router: Router) {
  }

  ngOnInit(): void {
    this.loadCurrent();
  }

  doLogout(): void {
    this.authenticationService.logout();
    this.router.navigate(['login']).finally();
  }

  loadCurrent(): void {
    this.userService.current().subscribe(
      success => this.currentUser = success,
      error => this.snackBar.open('Failed to load current user', '', { duration: 5000})
    );
  }

}
