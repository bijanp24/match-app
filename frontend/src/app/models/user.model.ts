export interface User {
  id: string;
  firstName: string;
  lastName: string;
  email: string;
  profilePictureUrl?: string;
  bio?: string;
  dateOfBirth?: string;
  location?: string;
  createdAt: string;
}

export interface CreateUserDto {
  firstName: string;
  lastName: string;
  email: string;
  profilePictureUrl?: string;
  bio?: string;
  dateOfBirth?: string;
  location?: string;
}

export interface UpdateUserDto {
  firstName?: string;
  lastName?: string;
  profilePictureUrl?: string;
  bio?: string;
  dateOfBirth?: string;
  location?: string;
}
