export class FileHelper {
  static getFileName(path: string) {
    return path.split('/').pop() ?? path;
  }
  static open(path: string) {
    window.open(`https://localhost:7081/${path}`);
  }
}
