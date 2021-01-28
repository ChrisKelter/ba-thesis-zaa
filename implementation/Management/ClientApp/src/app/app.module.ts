import {BrowserModule} from '@angular/platform-browser';
import {NgModule} from '@angular/core';
import {AppRoutingModule} from './app-routing.module';
import {AppComponent} from './app.component';
import {HttpClientModule} from '@angular/common/http';
import {FormsModule} from '@angular/forms';
import {AuthConfig, OAuthModule, OAuthModuleConfig, OAuthStorage} from 'angular-oauth2-oidc';
import {authConfig, oauthModuleConfig} from './oauth.config';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import {StorageService} from "./auth/storage.service";
import { ManageProductComponent } from './secured/manage-product/manage-product.component';
import { ManageUserComponent } from './secured/manage-user/manage-user.component';
import { LoginComponent } from './login/login.component';
import { SecuredComponent } from './secured/secured.component';
import { MaterialModule } from './material.module';


@NgModule({
  declarations: [
    AppComponent,
    ManageProductComponent,
    ManageUserComponent,
    LoginComponent,
    SecuredComponent,
  ],
    imports: [
        BrowserModule,
        HttpClientModule,
        FormsModule,
        AppRoutingModule,
        OAuthModule.forRoot(oauthModuleConfig),
        BrowserAnimationsModule,
        MaterialModule
    ],
  providers: [
    {
      provide: OAuthStorage,
      useClass: StorageService
    },
    {
      provide: AuthConfig,
      useValue: authConfig
    }
  ],
  bootstrap: [AppComponent]
})
export class AppModule {
}
