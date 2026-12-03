import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { BlogBanner } from '../../components/blog-banner/blog-banner';
import { RecentPosts } from '../../components/recent-posts/recent-posts';

@Component({
  selector: 'app-jta250-rosslare-face-reader-time-clock',
  imports: [RouterLink, BlogBanner, RecentPosts],
  templateUrl: './jta250-rosslare-face-reader-time-clock.html',
  styleUrl: './jta250-rosslare-face-reader-time-clock.css',
})
export class Jta250RosslareFaceReaderTimeClock {}
