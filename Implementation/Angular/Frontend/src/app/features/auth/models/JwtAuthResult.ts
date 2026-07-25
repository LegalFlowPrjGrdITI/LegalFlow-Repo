export interface JwtAuthResult {
  accessToken: string;
  // refreshToken: RefreshToken;
}

export interface RefreshToken {
  displayName: string;
  email: string;
  tokenString: string;
  expireAt: string;
}
