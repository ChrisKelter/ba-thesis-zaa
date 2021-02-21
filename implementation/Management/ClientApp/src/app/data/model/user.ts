import {Product} from './product';

export class User {
  id?: string;
  username = '';
  email = '';
  firstName = '';
  lastName = '';
  password?: string;
  createObjectDateTime?: Date | undefined;
  updateObjectDateTime?: Date | undefined;
}
