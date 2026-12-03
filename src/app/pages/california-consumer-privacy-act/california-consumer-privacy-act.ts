import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { RecentPosts } from '../../components/recent-posts/recent-posts';
import { BlogBanner } from '../../components/blog-banner/blog-banner';

@Component({
  selector: 'app-california-consumer-privacy-act',
  imports: [RouterLink, RecentPosts, BlogBanner],
  templateUrl: './california-consumer-privacy-act.html',
  styleUrl: './california-consumer-privacy-act.css',
})
export class CaliforniaConsumerPrivacyAct {}
