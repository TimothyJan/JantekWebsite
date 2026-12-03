import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { RecentPosts } from '../../components/recent-posts/recent-posts';
import { BlogBanner } from '../../components/blog-banner/blog-banner';

@Component({
  selector: 'app-jta250-uapocket-time-clock',
  imports: [RouterLink, RecentPosts, BlogBanner],
  templateUrl: './jta250-uapocket-time-clock.html',
  styleUrl: './jta250-uapocket-time-clock.css',
})
export class Jta250UapocketTimeClock {}
