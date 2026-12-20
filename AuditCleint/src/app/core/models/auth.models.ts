export interface LoginCredentials {
  usernameOrEmployeeCode: string;
  password: string;
}

export interface LoginResponse {
  token?: string;
  accessToken?: string;
  jwt?: string;
  data?: {
    token?: string;
    accessToken?: string;
    user?: any;
  };
  user?: {
    usernameOrEmployeeCode?: string;
    name?: string;
    role?: string;
    [key: string]: any;
  };
  message?: string;
  [key: string]: any;
}

export interface AuthState {
  token: string | null;
  usernameOrEmployeeCode: string | null;
  isAuthenticated: boolean;
}

export interface ChangePasswordRequest {
  currentPassword: string;
  newPassword: string;
  confirmNewPassword: string;
}
