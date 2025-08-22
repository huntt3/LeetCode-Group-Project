<!-- 
# Name: Trevor Hunt, Anna Moorhead, Leonie Troeger, Ben Klein
# email: huntt3@mail.uc.edu, moorheaa@mail.uc.edu, troegele@mail.uc.edu, kleinbw@mail.uc.edu
# Assignment Title: Final Project
# Due Date:12/6/2023
# Course: IS 3050
# Semester/Year: Fall 2023

# File Name: index.aspx Group10_FinalProject
# Brief Description of this file: A dropdown of leetcode problems and a button to select one. Labels to describe each question, give a test case, and its solution.
# Citations:
 -->
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="index.aspx.cs" Inherits="Group10_FinalProject.index" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Group10_Final Project</title>
    <style type="text/css">
            .easy {
                background-color: #B6FFCE;
            }
            .medium{
                background-color: #F3C583;
            }
            .hard{
                background-color: #FFA8A8;
            }
     </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>

          <p> 
            <asp:Label ID="lblCase" runat="server" Text="Choose a Case"></asp:Label>
          </p> 

            <asp:DropDownList ID="ddlChooseProblem" runat="server">
                  <asp:ListItem Value ="1"> Easy: Longest Common Prefix </asp:ListItem>
                  <asp:ListItem Value ="2"> Medium: Find First and Last Position of Element in Sorted Array </asp:ListItem>
                  <asp:ListItem Value ="3"> Medium: kth Factor of N </asp:ListItem>
                  <asp:ListItem Value ="4"> Hard: Median of Two Sorted Arrays</asp:ListItem>
            </asp:DropDownList>

            <asp:Button ID="cmdChooseProblem" runat="server" Text="Choose" OnClick="cmdChooseProblem_Click" />
        </div>

        <div runat="server" id="divHardSolution" class="hard" >
            <div>
                <asp:Label ID="lblHardDescription" runat="server" Text="Given two sorted arrays nums1 and nums2 of size m and n respectively, return the median of the two sorted arrays."></asp:Label>
            </div>
            <div>
                <asp:Label ID="lblHardTestCase" runat="server" Text="Test Case: [1,3], [2]"></asp:Label>
            </div>
            <div>
                <asp:Label ID="lblHardResult" runat="server" Text=""></asp:Label>
            </div>
        </div>

        <div runat="server" id="divMedium1Solution" class="medium">
            <div>
                <asp:Label ID="lblMedium1Description" runat="server" Text="Given an array of integers nums sorted in non-decreasing order, find the starting and ending position of a given target value.
If target is not found in the array, return [-1, -1].
You must write an algorithm with O(log n) runtime complexity."></asp:Label>
            </div>
            <div>
                <asp:Label ID="lblMedium1TestCase" runat="server" Text="Test Case: nums = [5,7,7,8,8,10], target = 8"></asp:Label>
            </div>
            <div>
                <asp:Label ID="lblMedium1Result" runat="server" Text="Label"></asp:Label>
            </div>
        </div>

        <div runat="server" id="divMedium2Solution" class="medium">
            <div>
                <asp:Label ID="lblMedium2Description" runat="server" Text="You are given two positive integers n and k. A factor of an integer n is defined as an integer i where n % i == 0.

Consider a list of all factors of n sorted in ascending order, return the kth factor in this list or return -1 if n has less than k factors."></asp:Label>
            </div>
            <div>
                <asp:Label ID="lblMedium2TestCase" runat="server" Text="Test Case: n = 12, k = 3"></asp:Label>
            </div>
            <div>
                <asp:Label ID="lblMedium2Result" runat="server" Text="Label"></asp:Label>
            </div>
        </div>

        <div runat="server" id="divEasySolution" class="easy">
            <div>
                <asp:Label ID="lblEasyDescription" runat="server" Text="Write a function to find the longest common prefix string amongst an array of strings.

If there is no common prefix, return an empty string &quot&quot."></asp:Label>
            </div>
            <div>
                <asp:Label ID="lblEasyTestCase" runat="server" Text="Test Case: [&quotflower&quot,&quotflow&quot,&quotflight&quot]"></asp:Label>
            </div>
            <div>
                <asp:Label ID="lblEasyResult" runat="server" Text="Label"></asp:Label>
            </div>
        </div>

        
    </form>
</body>
</html>