import { Pipe, PipeTransform } from '@angular/core';
import { DateTime } from 'luxon';

const DATE_TIME_FORMAT: string = 'dd LLL y, HH:mm';

/**
 * Pipe which uses luxon library to format passed date
 * default format is set to dd LLL y, HH:mm
 */
@Pipe({
  standalone: true,
  name: 'dateFormatPipe',
})
export class DateFormatPipe implements PipeTransform {
  public transform(
    value: DateTime | Date | string | number,
    format: string = DATE_TIME_FORMAT,
  ): string {
    if (!value) {
      return '';
    }

    let luxonDate: DateTime;

    /* eslint-disable no-param-reassign */
    if (typeof value === 'string') {
      if (value.indexOf('T') === -1) {
        value = value.replace(' ', 'T');
      }

      luxonDate = DateTime.fromISO(value);
    } else if (typeof value === 'number') {
      luxonDate = DateTime.fromMillis(value);
    } else if (value instanceof Date) {
      luxonDate = DateTime.fromJSDate(value);
    } else {
      luxonDate = value;
    }

    return luxonDate.toFormat(format);
  }
}
