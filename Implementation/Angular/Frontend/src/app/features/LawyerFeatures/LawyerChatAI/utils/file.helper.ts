import { environment } from '../../../../environments/environment';

export class FileHelper {
  static getFileName(path: string) {
    return path.split('/').pop() ?? path;
  }
  static open(path: string) {
    window.open(` ${environment.BACK}${path}`);
  }
}
