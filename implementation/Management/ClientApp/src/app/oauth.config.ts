import {AuthConfig, OAuthModuleConfig} from 'angular-oauth2-oidc';
import {environment as env} from '../environments/environment';

export const oauthModuleConfig: OAuthModuleConfig = {
  resourceServer: {
    allowedUrls: [env.apiServer],
    sendAccessToken: false,
  }
};

export const authConfig: AuthConfig = {
  issuer: env.authServer,
  // loginUrl: env.authServer + '/connect/authorize',
  // tokenEndpoint: env.authServer + '/connect/token',
  redirectUri: env.frontendServer + '/login',
  logoutUrl: env.frontendServer + '/login',
  clientId: env.clientId,
  scope: env.scope,
  responseType: 'code',
  showDebugInformation: !env.production,
};
