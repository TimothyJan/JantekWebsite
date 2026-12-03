import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { BlogBanner } from '../../components/blog-banner/blog-banner';
import { RecentPosts } from '../../components/recent-posts/recent-posts';

@Component({
  selector: 'app-nj-paid-sick-leave-act-for-new-jersey-customers',
  imports: [RouterLink, BlogBanner, RecentPosts],
  templateUrl: './nj-paid-sick-leave-act-for-new-jersey-customers.html',
  styleUrl: './nj-paid-sick-leave-act-for-new-jersey-customers.css',
})
export class NjPaidSickLeaveActForNewJerseyCustomers {}
