import {BrowserModule} from '@angular/platform-browser';
import {NgModule} from '@angular/core';
import {AppRoutingModule} from './app-routing.module';
import {AppComponent} from './app.component';
import {HttpClientModule} from '@angular/common/http';
import {FormsModule} from '@angular/forms';
import {AuthConfig, OAuthModule, OAuthModuleConfig, OAuthStorage} from 'angular-oauth2-oidc';
import {authConfig, oauthModuleConfig} from './oauth.config';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import {StorageService} from './auth/storage.service';
import { ManageProductComponent } from './secured/manage-product/manage-product.component';
import { ManageUserComponent } from './secured/manage-user/manage-user.component';
import { LoginComponent } from './login/login.component';
import { SecuredComponent } from './secured/secured.component';
import { MaterialModule } from './material.module';
import {AUTH_SERVICE, AuthModule, PROTECTED_FALLBACK_PAGE_URI, PUBLIC_FALLBACK_PAGE_URI} from "ngx-auth";
import {AuthenticationService} from "./auth/authentication.service";
import { ManageUserDialogComponent } from './secured/manage-user/manage-user-dialog/manage-user-dialog.component';
import { ManageProductDialogComponent } from './secured/manage-product/manage-product-dialog/manage-product-dialog.component';
import { ConfirmDialogComponent } from './confirm-dialog/confirm-dialog.component';
import { AssignUsersDialogComponent } from './secured/manage-product/assign-users-dialog/assign-users-dialog.component';
import { AssignProductsDialogComponent } from './secured/manage-user/assign-products-dialog/assign-products-dialog.component';


@NgModule({
  declarations: [
    AppComponent,
    ManageProductComponent,
    ManageUserComponent,
    LoginComponent,
    SecuredComponent,
    ManageUserDialogComponent,
    ManageProductDialogComponent,
    ConfirmDialogComponent,
    AssignUsersDialogComponent,
    AssignProductsDialogComponent,
  ],
    imports: [
        BrowserModule,
        HttpClientModule,
        FormsModule,
        AppRoutingModule,
        OAuthModule.forRoot(oauthModuleConfig),
        BrowserAnimationsModule,
        MaterialModule,
      AuthModule
    ],
  providers: [
    {
      provide: OAuthStorage,
      useClass: StorageService
    },
    {
      provide: AuthConfig,
      useValue: authConfig
    },
    { provide: PROTECTED_FALLBACK_PAGE_URI, useValue: '/' },
    { provide: PUBLIC_FALLBACK_PAGE_URI, useValue: '/login' },
    { provide: AUTH_SERVICE, useClass: AuthenticationService }
  ],
  bootstrap: [AppComponent]
})
export class AppModule {
}
