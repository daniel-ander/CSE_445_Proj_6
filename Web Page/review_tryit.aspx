<%@ Page Title="Facility Reviews TryIt" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="review_tryit.aspx.cs" Inherits="review_app.review_tryit" %>

<%@ Register TagPrefix="uc" TagName="rating_form" Src="~/rating_form.ascx" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <style>
        .tryit { background: #f7f7f7; border: 1px solid #ddd; padding: 12px; margin-top: 12px; }
        table.session_table td, table.session_table th { border: 1px solid #999; padding: 6px; }
    </style>


    <%-- ================= introduction part ============== --%>

    <h1>Facility Reviews - TryIt (Nathan)</h1>

    <p>
        TryIt sections for the facility review components listed in the Service Directory on the
        <a href="Default.aspx">Default page</a>. Members use the same components for real on the Member page,
        where the facility is picked from Facilities.xml and the review is saved under the logged in name.
    </p>

    <p>
        Facility ids are the position of the facility in Facilities.xml:
        1 Desert Valley Medical Center, 2 Lakeside Urgent Care, 3 Sunrise Family Clinic,
        4 Mesa General Hospital, 5 Phoenix Community Health.
    </p>

    <p>Review service address: <%= review_app.review_client.get_service_url() %></p>


    <h3>How to test (test cases)</h3>
    <ol>
        <li>Service: in TryIt 4 enter facility 1 and press "Get reviews". The sample reviews are listed (two before anyone adds more). Press "Get average" for 1, the result is 7 while only the two samples exist.</li>

        <li>Service: add a review with facility 1, user tester, rating 9, comment "Great staff". The result is "Review saved", the new review shows up in "Get reviews", and it is stored in Reviews.xml.</li>

        <li>Service validation: rating 11, an empty comment, or an empty user name each return a message explaining what is wrong.</li>
        <li>User control: in TryIt 5 enter facility 3, pick a rating, type a comment and press "Submit review".</li>

        <li>Session state: in TryIt 5 type a comment but do not submit. Press any other button on the page, then press "Reload page". The draft is still in the form and is listed in TryIt 6.</li>
        <li>Session state: in TryIt 6 set the user name to your own name. The rating form now reviews under that name.</li>
        <li>Cookie: in TryIt 7 enter 4 and press "Set cookie". Close the browser, open this page again, and the cookie still shows facility 4. On the Member page the facility list starts on facility 4. "Clear cookie" removes it.</li>
        <li>Member page: log in (TA / Cse445!), pick a facility, write a review. It is listed under the facility right away with the logged in name.</li>
    </ol>



    <%-- =========== TryIt 4 : web service ================= --%>

    <h2 id="tryit_service">TryIt 4 - Review web service</h2>
    <div class="tryit">

        <p><b>add_review</b></p>
        <p>
            Facility ID: <asp:TextBox ID="txt_add_facility_id" runat="server" Width="60px" Text="1" />

            User name:   <asp:TextBox ID="txt_add_user_name" runat="server" Width="100px" Text="tester" />
            Rating:      <asp:TextBox ID="txt_add_rating" runat="server" Width="40px" Text="9" />

            Comment:     <asp:TextBox ID="txt_add_comment" runat="server" Width="260px" Text="Great staff" />

            <asp:Button ID="btn_add_review" runat="server" Text="Add review" OnClick="on_add_review_click" />
        </p>
        <p>Result: <asp:Label ID="lbl_add_result" runat="server" Font-Bold="true" /></p>


        <p><b>get_reviews</b></p>
        <p>
            Facility ID: <asp:TextBox ID="txt_get_facility_id" runat="server" Width="60px" Text="1" />

            <asp:Button ID="btn_get_reviews" runat="server" Text="Get reviews" OnClick="on_get_reviews_click" />
        </p>
        <p>Result: <asp:Label ID="lbl_get_result" runat="server" Font-Bold="true" /></p>
        <asp:BulletedList ID="lst_reviews" runat="server" />


        <p><b>get_average_rating</b></p>
        <p>
            Facility ID: <asp:TextBox ID="txt_avg_facility_id" runat="server" Width="60px" Text="1" />
            <asp:Button ID="btn_get_average" runat="server" Text="Get average" OnClick="on_get_average_click" />
        </p>

        <p>Result: <asp:Label ID="lbl_avg_result" runat="server" Font-Bold="true" /></p>
    </div>



    <%-- ============= TryIt 5 : user control ============== --%>

    <h2 id="tryit_control">TryIt 5 - Rating form user control</h2>
    <div class="tryit">

        <p>The box below is the rating_form.ascx user control. It submits through the review web service.</p>

        <uc:rating_form ID="rating_form1" runat="server" />
    </div>



    <%-- ============ TryIt 6 : session state ============== --%>

    <h2 id="tryit_session">TryIt 6 - Session state</h2>
    <div class="tryit">

        <p>
            Set user name:

            <asp:TextBox ID="txt_user_name" runat="server" Width="120px" />
            <asp:Button ID="btn_set_user" runat="server" Text="Set user" OnClick="on_set_user_click" />
        </p>


        <p>Values stored in session state right now:</p>

        <table class="session_table">
            <tr><th>Session key</th><th>Value</th></tr>

            <tr><td>user_name</td><td><asp:Label ID="lbl_session_user" runat="server" /></td></tr>

            <tr><td>selected_facility_id</td><td><asp:Label ID="lbl_session_facility" runat="server" /></td></tr>

            <tr><td>draft_rating</td><td><asp:Label ID="lbl_session_draft_rating" runat="server" /></td></tr>

            <tr><td>draft_comment</td><td><asp:Label ID="lbl_session_draft_comment" runat="server" /></td></tr>
        </table>


        <p>
            <a href="review_tryit.aspx#tryit_control">Reload page</a> (a fresh request, the draft comes back from session state)

            &nbsp;&nbsp;
            <asp:Button ID="btn_clear_session" runat="server" Text="Clear session" OnClick="on_clear_session_click" />
        </p>
    </div>



    <%-- ============ TryIt 7 : cookie ============== --%>

    <h2 id="tryit_cookie">TryIt 7 - Cookie (last facility viewed)</h2>
    <div class="tryit">

        <p>
            Facility ID: <asp:TextBox ID="txt_cookie_facility" runat="server" Width="60px" Text="4" />
            <asp:Button ID="btn_set_cookie" runat="server" Text="Set cookie" OnClick="on_set_cookie_click" />
            &nbsp;
            <asp:Button ID="btn_clear_cookie" runat="server" Text="Clear cookie" OnClick="on_clear_cookie_click" />
        </p>

        <p>Cookie last_facility_id right now: <asp:Label ID="lbl_cookie_value" runat="server" Font-Bold="true" /></p>
        <p><asp:Label ID="lbl_cookie_result" runat="server" /></p>
    </div>

</asp:Content>
