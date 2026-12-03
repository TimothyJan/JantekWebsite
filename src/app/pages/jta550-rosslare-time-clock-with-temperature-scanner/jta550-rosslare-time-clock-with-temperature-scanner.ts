import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { BlogBanner } from '../../components/blog-banner/blog-banner';
import { RecentPosts } from '../../components/recent-posts/recent-posts';

@Component({
  selector: 'app-jta550-rosslare-time-clock-with-temperature-scanner',
  imports: [RouterLink, BlogBanner, RecentPosts],
  templateUrl: './jta550-rosslare-time-clock-with-temperature-scanner.html',
  styleUrl: './jta550-rosslare-time-clock-with-temperature-scanner.css',
})
export class Jta550RosslareTimeClockWithTemperatureScanner {}
