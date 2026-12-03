import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { BlogBanner } from '../../components/blog-banner/blog-banner';
import { RecentPosts } from '../../components/recent-posts/recent-posts';

@Component({
  selector: 'app-payroll-based-journal',
  imports: [RouterLink, BlogBanner, RecentPosts],
  templateUrl: './payroll-based-journal.html',
  styleUrl: './payroll-based-journal.css',
})
export class PayrollBasedJournal {}
