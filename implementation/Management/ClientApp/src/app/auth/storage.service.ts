import { Injectable } from '@angular/core';
import {OAuthStorage} from 'angular-oauth2-oidc';
import {environment as env} from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class StorageService extends OAuthStorage{
  private type = StorageType.SESSION_STORAGE;
  constructor() {
    super();
  }

  public setType(type: StorageType): void {
    localStorage.setItem(env.storageType, String(type));
    this.type = type;
  }

  private loadType(): void {
    const type = localStorage.getItem(env.storageType);
    if (type) {
      this.type = Number.parseInt(type, 10);
    }
  }

  getItem(key: string): string | null {
    this.loadType();
    switch (this.type) {
      case StorageType.LOCAL_STORAGE:
        return localStorage.getItem(key);
      case StorageType.SESSION_STORAGE:
        return sessionStorage.getItem(key);
    }
  }

  removeItem(key: string): void {
    this.loadType();

    switch (this.type) {
      case StorageType.LOCAL_STORAGE:
        localStorage.removeItem(key);
        break;
      case StorageType.SESSION_STORAGE:
        sessionStorage.removeItem(key);
    }
  }

  setItem(key: string, data: string): void {
    this.loadType();

    switch (this.type) {
      case StorageType.LOCAL_STORAGE:
        localStorage.setItem(key, data);
        break;
      case StorageType.SESSION_STORAGE:
        sessionStorage.setItem(key, data);
    }
  }
}

export enum StorageType {
  SESSION_STORAGE,
  LOCAL_STORAGE
}
